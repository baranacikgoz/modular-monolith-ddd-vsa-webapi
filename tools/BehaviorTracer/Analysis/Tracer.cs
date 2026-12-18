using BehaviorTracer.Model;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace BehaviorTracer.Analysis;

/// <summary>
///     Walks an entry point down through everything it calls and lists what can happen: a refusal, a write, a raised
///     or published message and what its handlers do, a cross-module request, a database change and the rows that
///     follow from it by the persistence model, a call on the effect path list. Every effect carries the full condition from the entry point down to it. An effect whose
///     condition the call site has already decided false is not listed as an effect; it is listed as suppressed with
///     the condition that closed it.
/// </summary>
internal sealed class Tracer
{
    private const int MaxDepth = 14;
    private const int MaxVisits = 40_000;

    private readonly ProgramIndex _index;
    private readonly EffectPathList _effectPaths;
    private readonly MethodResolver _resolver;
    private readonly Evaluator _evaluator;
    private readonly RowChanges _rows;
    private readonly Newness _newness;

    public Tracer(ProgramIndex index, EffectPathList effectPaths)
    {
        _index = index;
        _effectPaths = effectPaths;
        _resolver = new MethodResolver(index);
        _evaluator = new Evaluator(index, _resolver);
        _rows = new RowChanges(index.Persistence);
        _newness = new Newness(index);
    }

    public BehaviorCard Trace(EntryPoint entry)
    {
        var run = new Run();
        if (_index.TryGetBody(entry.MethodKey, out var body))
        {
            var arguments = new Value[body.Parameters.Count];
            Array.Fill(arguments, Value.Unknown);
            var type = entry.ConcreteType ?? _index.DeclaringType(entry.MethodKey);
            var subject = new Subject(null, false, Types: type is null ? null : _index.TypeArgumentsOf(type));
            Walk(run, entry.MethodKey, arguments, type, subject, [], [], 0);
        }

        return new BehaviorCard(entry.Kind, entry.Id, entry.Route, entry.Schedule, run.Effects, run.Suppressed);
    }

    private static string ShortName(string methodKey) => string.Join('.', EntryDiscovery.MethodName(methodKey).Split('.').TakeLast(3));

    private static bool IsNoise(IMethodSymbol method) =>
        Conventions.NoiseTypeSuffixes.Any(suffix => method.ContainingType.Name.EndsWith(suffix, StringComparison.Ordinal));

    private static bool IsPlatform(MethodBody body) => body.Project.StartsWith(Conventions.PlatformProjectPrefix, StringComparison.Ordinal);

    private static IReadOnlyList<string> Hop(Scope scope, string label) => [.. scope.Via, label];

    private void Walk(
        Run run,
        string key,
        Value[] arguments,
        string? thisType,
        Subject subject,
        IReadOnlyList<string> via,
        IReadOnlyList<Condition> inherited,
        int depth)
    {
        if (depth > MaxDepth || run.Visits++ > MaxVisits || !_index.TryGetBody(key, out var body) || !run.Stack.Add(key))
        {
            return;
        }

        try
        {
            var frame = new Frame(thisType, subject);
            for (var i = 0; i < body.Parameters.Count && i < arguments.Length; i++)
            {
                frame.Variables[body.Parameters[i]] = arguments[i];
            }

            var scope = new Scope(run, key, body, frame, [.. via, ShortName(key)], inherited);
            foreach (var node in body.Node.DescendantNodes())
            {
                Visit(scope, node, depth);
            }
        }
        finally
        {
            run.Stack.Remove(key);
        }
    }

    private void Visit(Scope scope, SyntaxNode node, int depth)
    {
        switch (node)
        {
            case MemberAccessExpressionSyntax access:
                RefusalByMember(scope, access);
                break;
            case AssignmentExpressionSyntax assignment:
                Assignment(scope, assignment, depth);
                break;
            case PrefixUnaryExpressionSyntax step when IsStep(step):
                Write(scope, step, step.Operand, null, depth);
                break;
            case PostfixUnaryExpressionSyntax step when IsStep(step):
                Write(scope, step, step.Operand, null, depth);
                break;
            case BaseObjectCreationExpressionSyntax creation:
                Construction(scope, creation, depth);
                break;
            case ArgumentSyntax argument:
                FollowMethodGroup(scope, argument, depth);
                break;
            case InvocationExpressionSyntax call:
                Invocation(scope, call, depth);
                break;
        }
    }

    // ---------------------------------------------------------------- effects

    private void RefusalByMember(Scope scope, MemberAccessExpressionSyntax access)
    {
        var symbol = scope.Body.Model.GetSymbolInfo(access).Symbol;
        if (symbol is not (IPropertySymbol or IFieldSymbol)
            || !symbol.ContainingType.Name.EndsWith(Conventions.ErrorHolderSuffix, StringComparison.Ordinal)
            || scope.Body.Model.GetTypeInfo(access).Type?.Name != Conventions.ErrorTypeName)
        {
            return;
        }

        Refusal(scope, access, $"{symbol.ContainingType.Name}.{access.Name}", symbol);
    }

    // ---------------------------------------------------------------- writes

    private static bool IsStep(SyntaxNode node) =>
        node.Kind() is SyntaxKind.PreIncrementExpression or SyntaxKind.PreDecrementExpression
            or SyntaxKind.PostIncrementExpression or SyntaxKind.PostDecrementExpression;

    private void Assignment(Scope scope, AssignmentExpressionSyntax assignment, int depth)
    {
        if (assignment.Left is TupleExpressionSyntax targets)
        {
            var values = assignment.Right as TupleExpressionSyntax;
            for (var i = 0; i < targets.Arguments.Count; i++)
            {
                Write(scope, assignment, targets.Arguments[i].Expression, values?.Arguments[i].Expression, depth);
            }

            return;
        }

        // A compound assignment combines the right side with what is there, so the right side is not what gets written.
        var whole = assignment.Kind() is SyntaxKind.SimpleAssignmentExpression or SyntaxKind.CoalesceAssignmentExpression;
        Write(scope, assignment, assignment.Left, whole ? assignment.Right : null, depth);
    }

    private void Write(Scope scope, SyntaxNode at, ExpressionSyntax target, ExpressionSyntax? value, int depth)
    {
        var model = scope.Body.Model;
        var symbol = model.GetSymbolInfo(target).Symbol;
        var property = symbol as IPropertySymbol ?? (symbol is IFieldSymbol field ? BackedProperty(scope, field) : null);
        if (property is null || StateOwner(scope, property, target) is not { } owner)
        {
            return;
        }

        var written = value is null ? Value.Unknown : _evaluator.Evaluate(value, model, scope.Frame);
        var building = Builds(scope, at, target);
        var receiver = MethodResolver.ReceiverOf(target);
        var declaredByValue = _index.Persistence.IsValue(property.ContainingType);

        // A value that is only being built is stored nowhere yet: the write of the owner that takes it lists it. A change
        // of a stored value is a change of the member it lives under. A member that leads to dependents keeps no column of
        // its owner, because the key is the dependent's: assigning it inserts or deletes their rows, which are listed below.
        List<Condition>? when;
        if ((declaredByValue && building) || _index.Persistence.DependentOf(property.ContainingType, PersistenceModel.Held(property.Type)) is not null)
        {
            when = TryOpen(scope, at, out var open, out _) ? open : null;
        }
        else if (declaredByValue && HolderOf(scope, receiver, property.ContainingType) is { } holder)
        {
            when = Emit(scope, at, EffectKind.Writes, $"{holder.Entity}.{holder.Member}", null);
        }
        else
        {
            when = Emit(scope, at, EffectKind.Writes, $"{owner}.{property.Name}", written is ConstantValue ? written.ToString() : null);
        }

        if (when is null)
        {
            return;
        }

        var holdsNothing = building || PathConditions.RequiresNull(at, scope.Body.Node, target);
        EmitRows(scope, at, _rows.OfAssignment(property.ContainingType, property.Type, value, written, holdsNothing));

        // A setter with a body does more than store; a write to the backing field does not run it.
        if (symbol is IPropertySymbol && property.SetMethod is { } setter)
        {
            var subject = new Subject(
                RowOn(WrittenObject(scope, target), property.ContainingType), building,
                declaredByValue ? HolderOf(scope, receiver, property.ContainingType) : null,
                TypesAt(scope, receiver, setter));
            Walk(
                scope.Run, ProgramIndex.Key(setter), [written], MethodResolver.ConcreteTypeOf(receiver, scope.Frame, model),
                subject, scope.Via, when, depth + 1);
        }
    }

    // The expression behind x! and (x).
    private static ExpressionSyntax? Unwrapped(ExpressionSyntax? expression) => expression switch
    {
        PostfixUnaryExpressionSyntax suppressed => Unwrapped(suppressed.Operand),
        ParenthesizedExpressionSyntax parenthesized => Unwrapped(parenthesized.Expression),
        _ => expression
    };

    // The entity member under which the value that an expression stands for lives, as far as the code on the way says.
    private Holder? HolderOf(Scope scope, ExpressionSyntax? receiver, ITypeSymbol value)
    {
        receiver = Unwrapped(receiver);
        if (receiver is null or ThisExpressionSyntax or BaseExpressionSyntax)
        {
            return scope.Frame.Subject.Holder ?? _index.Persistence.OnlyHolderOf(value);
        }

        if (scope.Body.Model.GetSymbolInfo(receiver).Symbol is not IPropertySymbol property)
        {
            return _index.Persistence.OnlyHolderOf(value);
        }

        return _index.Persistence.IsValue(property.ContainingType)
            ? HolderOf(scope, MethodResolver.ReceiverOf(receiver), property.ContainingType)
            : new Holder(property.ContainingType.Name, property.Name);
    }

    // What the card calls the type whose state a write changes: a domain or row type by its own name, and a base class
    // of a row type by the name of the row the write works on. Null when the write changes no such state.
    private string? StateOwner(Scope scope, IPropertySymbol property, ExpressionSyntax target)
    {
        var declaring = property.ContainingType;
        var ownName = property.ContainingNamespace?.ToString()?.Contains(Conventions.DomainNamespacePart, StringComparison.Ordinal) == true
                      || _index.Persistence.IsRow(declaring);
        return ownName ? declaring.Name : RowOn(WrittenObject(scope, target), declaring)?.Name;
    }

    // The type of the object whose member is written: the receiver, the object an initializer fills, or this.
    private static ITypeSymbol? WrittenObject(Scope scope, ExpressionSyntax target) =>
        target.Parent is AssignmentExpressionSyntax { Parent: InitializerExpressionSyntax { Parent: BaseObjectCreationExpressionSyntax creation } }
            ? scope.Body.Model.GetTypeInfo(creation).Type
            : ObjectOf(scope, MethodResolver.ReceiverOf(target));

    private static ITypeSymbol? ObjectOf(Scope scope, ExpressionSyntax? receiver) =>
        receiver is null or ThisExpressionSyntax or BaseExpressionSyntax
            ? scope.Frame.Subject.Row
            : scope.Body.Model.GetTypeInfo(receiver).Type;

    // The row type that code declared by this type works on, when the object is a row of it.
    private ITypeSymbol? RowOn(ITypeSymbol? on, INamedTypeSymbol declaring)
    {
        if (!_index.Persistence.IsRow(on))
        {
            return null;
        }

        for (var type = on; type is not null; type = type.BaseType)
        {
            if (SymbolEqualityComparer.Default.Equals(type.OriginalDefinition, declaring.OriginalDefinition))
            {
                return on;
            }
        }

        return null;
    }

    // A write to an object that is only being built: in its initializer, or to an object that is new.
    private bool Builds(Scope scope, SyntaxNode at, ExpressionSyntax target) =>
        at.Parent is InitializerExpressionSyntax || IsNewObject(scope, MethodResolver.ReceiverOf(target));

    private bool IsNewObject(Scope scope, ExpressionSyntax? receiver) =>
        _newness.IsNew(receiver, scope.Body.Model, scope.Frame);

    // The parameters of a call that are handed an object created on the way here.
    private HashSet<string>? NewArguments(Scope scope, InvocationExpressionSyntax call)
    {
        if (scope.Body.Model.GetOperation(call) is not IInvocationOperation operation)
        {
            return null;
        }

        var names = operation.Arguments
            .Where(a => a.Value.Syntax is ExpressionSyntax value && IsNewObject(scope, value))
            .Select(a => a.Parameter?.Name)
            .OfType<string>()
            .ToHashSet(StringComparer.Ordinal);
        return names.Count == 0 ? null : names;
    }

    private Subject SubjectOf(Scope scope, ExpressionSyntax? receiver, IMethodSymbol method)
    {
        var types = TypesAt(scope, receiver, method);
        if (method.IsStatic)
        {
            return new Subject(null, false, Types: types);
        }

        var holder = _index.Persistence.IsValue(method.ContainingType) ? HolderOf(scope, receiver, method.ContainingType) : null;
        return new Subject(RowOn(ObjectOf(scope, receiver), method.ContainingType), IsNewObject(scope, receiver), holder, types);
    }

    // What the type parameters stand for inside a method called here: what they stand for at the call, for a call on the
    // same object, the type arguments of the receiver and of its base classes, and those of the method itself.
    private static Dictionary<string, ITypeSymbol> TypesAt(Scope scope, ExpressionSyntax? receiver, IMethodSymbol method)
    {
        var types = receiver is null or ThisExpressionSyntax or BaseExpressionSyntax && scope.Frame.Subject.Types is { } own
            ? new Dictionary<string, ITypeSymbol>(own, StringComparer.Ordinal)
            : new Dictionary<string, ITypeSymbol>(StringComparer.Ordinal);

        var on = receiver is null ? null : scope.Body.Model.GetTypeInfo(receiver).Type;
        for (var type = on as INamedTypeSymbol; type is not null; type = type.BaseType)
        {
            for (var i = 0; i < type.TypeArguments.Length; i++)
            {
                types.TryAdd(type.OriginalDefinition.TypeParameters[i].Name, scope.Frame.Subject.Bound(type.TypeArguments[i]));
            }
        }

        var parameters = (method.ReducedFrom ?? method).OriginalDefinition.TypeParameters;
        for (var i = 0; i < parameters.Length && i < method.TypeArguments.Length; i++)
        {
            types[parameters[i].Name] = scope.Frame.Subject.Bound(method.TypeArguments[i]);
        }

        return types;
    }

    // The property that shows what a field holds (_entries behind Entries). Inside its own accessor the write of the
    // field is the write of the property, which is listed already.
    private static IPropertySymbol? BackedProperty(Scope scope, IFieldSymbol field)
    {
        var name = field.Name.TrimStart('_');
        if (field.IsStatic || name.Length == 0)
        {
            return null;
        }

        var property = field.ContainingType.GetMembers(char.ToUpperInvariant(name[0]) + name[1..]).OfType<IPropertySymbol>().FirstOrDefault();
        var accessorOf = (scope.Body.Model.GetDeclaredSymbol(scope.Body.Node) as IMethodSymbol)?.AssociatedSymbol;
        return SymbolEqualityComparer.Default.Equals(accessorOf, property) ? null : property;
    }

    // The constructor of a row type is part of what writes the row.
    private void Construction(Scope scope, BaseObjectCreationExpressionSyntax creation, int depth)
    {
        var model = scope.Body.Model;
        if (model.GetSymbolInfo(creation).Symbol is not IMethodSymbol constructor
            || !_index.Persistence.IsRow(constructor.ContainingType)
            || !_index.TryGetBody(ProgramIndex.Key(constructor), out _)
            || !TryOpen(scope, creation, out var when, out _))
        {
            return;
        }

        Walk(
            scope.Run, ProgramIndex.Key(constructor), _evaluator.BindArguments(creation, constructor, model, scope.Frame),
            ProgramIndex.Key(constructor.ContainingType), new Subject(constructor.ContainingType, true), scope.Via, when, depth + 1);
    }

    // A method group passed as a delegate (Tap(business.RemovePhoto)) is a call: the work happens inside the helper that receives it.
    private void FollowMethodGroup(Scope scope, ArgumentSyntax argument, int depth)
    {
        if (argument.Expression is not (IdentifierNameSyntax or MemberAccessExpressionSyntax)
            || scope.Body.Model.GetSymbolInfo(argument.Expression).Symbol is not IMethodSymbol group)
        {
            return;
        }

        var key = ProgramIndex.Key(group);
        var receiver = MethodResolver.ReceiverOf(argument.Expression);
        var subject = SubjectOf(scope, receiver, group);
        if (!_index.TryGetBody(key, out var body) || (IsPlatform(body) && subject.Row is null) || IsNoise(group)
            || !TryOpen(scope, argument, out var when, out _))
        {
            return;
        }

        var arguments = new Value[body.Parameters.Count];
        Array.Fill(arguments, Value.Unknown);
        Walk(scope.Run, key, arguments, MethodResolver.ConcreteTypeOf(receiver, scope.Frame, scope.Body.Model), subject, scope.Via, when, depth + 1);
    }

    private void Invocation(Scope scope, InvocationExpressionSyntax call, int depth)
    {
        if (MethodResolver.TargetOf(call, scope.Body.Model) is not { } target)
        {
            return;
        }

        var shown = target.ReducedFrom ?? target;
        if (RefusalByFactory(scope, call, shown) || PublishMessage(scope, call, shown, depth) || ListedMessage(scope, call, target, shown, depth))
        {
            return;
        }

        CollectionMutation(scope, call, shown);
        DatabaseChange(scope, call, shown);

        // A listed helper (a static class) is the effect itself and is not walked. A listed interface is walked through its
        // outermost decorator, so a gate in front of the effect still shows.
        if (EffectPathCall(scope, call, target, shown) && shown.ContainingType.TypeKind != TypeKind.Interface)
        {
            return;
        }

        FollowCall(scope, call, target, shown, depth);
    }

    private bool RefusalByFactory(Scope scope, InvocationExpressionSyntax call, IMethodSymbol shown)
    {
        if (!shown.IsStatic
            || !shown.ContainingType.Name.EndsWith(Conventions.ErrorHolderSuffix, StringComparison.Ordinal)
            || shown.ReturnType.Name != Conventions.ErrorTypeName)
        {
            return false;
        }

        Refusal(scope, call, $"{shown.ContainingType.Name}.{shown.Name}()", shown);
        return true;
    }

    private bool PublishMessage(Scope scope, InvocationExpressionSyntax call, IMethodSymbol shown, int depth)
    {
        if (shown.Name is not (Conventions.RaiseMethod or Conventions.CollectMethod) || call.ArgumentList.Arguments.Count == 0)
        {
            return false;
        }

        var raised = shown.Name == Conventions.RaiseMethod;
        var argument = call.ArgumentList.Arguments[0].Expression;
        FollowMessage(
            scope, call, raised ? EffectKind.Raises : EffectKind.Publishes, raised ? "raises" : "publishes",
            scope.Body.Model.GetTypeInfo(argument).Type, argument, depth);
        return true;
    }

    // A listed call that carries a message (a publish on the bus, a request to another module) is an effect named after the
    // message, and the handlers of the message are walked with it as it is built here.
    private bool ListedMessage(Scope scope, InvocationExpressionSyntax call, IMethodSymbol target, IMethodSymbol shown, int depth)
    {
        if (!_effectPaths.TryGet(shown.ContainingType.Name, shown.Name, out var path)
            || path.Kind is not (EffectKind.Publishes or EffectKind.Requests)
            || call.ArgumentList.Arguments.Count == 0
            || shown.Parameters.Length == 0)
        {
            return false;
        }

        var verb = path.Kind == EffectKind.Publishes ? "publishes" : "requests";

        // Publish<T>(object values) names the message by its type argument: the argument only carries what fills it.
        if (target.IsGenericMethod && shown.Parameters[0].Type.SpecialType == SpecialType.System_Object)
        {
            FollowMessage(scope, call, path.Kind, verb, target.TypeArguments[0], null, depth);
            return true;
        }

        var argument = call.ArgumentList.Arguments[0].Expression;
        FollowMessage(scope, call, path.Kind, verb, scope.Body.Model.GetTypeInfo(argument).Type, argument, depth);
        return true;
    }

    // The effect itself, then every handler of the message, walked with the message exactly as it is built here.
    private void FollowMessage(
        Scope scope,
        InvocationExpressionSyntax call,
        EffectKind kind,
        string verb,
        ITypeSymbol? declared,
        ExpressionSyntax? argument,
        int depth)
    {
        foreach (var (type, message, picked) in Messages(scope, declared, argument))
        {
            var when = Emit(scope with { Inherited = [.. scope.Inherited, .. picked] }, call, kind, type?.Name ?? "?", null);
            if (when is null || type is null)
            {
                continue;
            }

            var hop = $"{verb} {type.Name}";
            if (kind == EffectKind.Requests && !ResponseCanCarryError(type))
            {
                scope.Run.Absorbing.Add(hop);
            }

            foreach (var handler in _index.HandlersOf(ProgramIndex.Key(type)))
            {
                Walk(scope.Run, handler.MethodKey, [message, Value.Unknown], handler.ConcreteType, default, Hop(scope, hop), when, depth + 1);
            }
        }
    }

    // A request handler answers with a response and a failure it meets inside is its own: what reaches the sender is what the
    // response says. Only a response with a member of the error type can hand a refusal on.
    private static bool ResponseCanCarryError(ITypeSymbol request)
    {
        var response = request.AllInterfaces
            .FirstOrDefault(i => i.Name == Conventions.RequestInterface && i.TypeArguments.Length == 1)?.TypeArguments[0];

        return response is null
               || response.GetMembers().Any(m => m is IPropertySymbol { Type.Name: Conventions.ErrorTypeName } or IFieldSymbol { Type.Name: Conventions.ErrorTypeName });
    }

    // A message declared only as a base type (a parameter, a local that takes one of two) is each of the types the code
    // can have built here. Where that is not known, the declared type is all there is to say.
    private IEnumerable<(ITypeSymbol? Type, Value Message, IReadOnlyList<Condition> When)> Messages(
        Scope scope, ITypeSymbol? declared, ExpressionSyntax? argument)
    {
        var message = argument is null ? Value.Unknown : _evaluator.Evaluate(argument, scope.Body.Model, scope.Frame);
        var open = declared is { IsAbstract: true } or { SpecialType: SpecialType.System_Object };
        return message switch
        {
            ObjectValue built when open => [(built.Type, built, [])],
            ChoiceValue choice when open => choice.Choices.Select(c => ((ITypeSymbol?)c.Object.Type, (Value)c.Object, c.When)),
            _ => [(declared, message, [])]
        };
    }

    // A list of values that nothing stores (in a request, in a local dictionary) is no write of anything.
    private Holder? StoredHolder(Scope scope, IPropertySymbol property, ExpressionSyntax collection) =>
        StateOwner(scope, property, collection) is { } owner ? new Holder(owner, property.Name) : null;

    // A change of a collection the domain type owns (_photos.Remove) is a change of that aggregate. A change of a
    // collection of dependents inserts or deletes their rows once it is saved, a change of a collection of values is a
    // change of the member that holds it.
    private void CollectionMutation(Scope scope, InvocationExpressionSyntax call, IMethodSymbol shown)
    {
        var model = scope.Body.Model;
        if (!Conventions.CollectionMutators.Contains(shown.Name)
            || shown.ContainingType.ContainingNamespace?.ToString() != "System.Collections.Generic"
            || call.Expression is not MemberAccessExpressionSyntax { Expression: var collection }
            || model.GetSymbolInfo(collection).Symbol is not { Kind: SymbolKind.Field or SymbolKind.Property } member)
        {
            return;
        }

        if (InDomainType(scope))
        {
            Emit(scope, call, EffectKind.Mutates, $"{ConditionText.Compact(collection)}.{shown.Name}", null);
        }

        if (model.GetTypeInfo(collection).Type is not { } type)
        {
            return;
        }

        var property = member as IPropertySymbol ?? BackedProperty(scope, (IFieldSymbol)member);
        if (property is not null && _index.Persistence.IsValue(PersistenceModel.Held(type)))
        {
            var holder = _index.Persistence.IsValue(member.ContainingType)
                ? HolderOf(scope, MethodResolver.ReceiverOf(collection), member.ContainingType)
                : StoredHolder(scope, property, collection);
            if (holder is { } held)
            {
                Emit(scope, call, EffectKind.Writes, $"{held.Entity}.{held.Member}", null);
            }

            return;
        }

        var building = IsNewObject(scope, MethodResolver.ReceiverOf(collection));
        EmitRows(scope, call, _rows.OfCollectionCall(member.ContainingType, type, shown.Name, building));
    }

    private static bool InDomainType(Scope scope)
    {
        var owner = scope.Body.Node.Ancestors().OfType<BaseTypeDeclarationSyntax>().FirstOrDefault();
        return owner is not null
               && scope.Body.Model.GetDeclaredSymbol(owner)?.ContainingNamespace?.ToString()?.Contains(Conventions.DomainNamespacePart, StringComparison.Ordinal) == true;
    }

    private void DatabaseChange(Scope scope, InvocationExpressionSyntax call, IMethodSymbol shown)
    {
        if (shown.ContainingType.Name == Conventions.DbSetType && shown.Name is "Add" or "AddRange")
        {
            Emit(scope, call, EffectKind.Inserts, scope.Frame.Subject.Bound(shown.ContainingType.TypeArguments[0]).Name, null);
        }
        else if (shown.ContainingType.Name == Conventions.DbSetType && shown.Name is "Remove" or "RemoveRange")
        {
            EmitRows(scope, call, _rows.OfDeletion(scope.Frame.Subject.Bound(shown.ContainingType.TypeArguments[0])));
        }
        else if (Conventions.BulkSqlMethods.Contains(shown.Name))
        {
            Emit(scope, call, EffectKind.BulkSql, shown.Name, null);
            SetBasedDelete(scope, call, shown);
        }
        else
        {
            SetBasedWrite(scope, call, shown);
        }
    }

    // A set-based delete names its rows by the type of the query it runs on. The database takes their dependents with them.
    private void SetBasedDelete(Scope scope, InvocationExpressionSyntax call, IMethodSymbol shown)
    {
        if (Conventions.SetBasedDeletes.Contains(shown.Name)
            && MethodResolver.ReceiverOf(call.Expression) is { } query
            && scope.Body.Model.GetTypeInfo(query).Type is { } type)
        {
            EmitRows(scope, call, _rows.OfSetBasedDeletion(scope.Frame.Subject.Bound(PersistenceModel.Held(type))));
        }
    }

    // A set-based update names each property it writes: SetProperty(x => x.Status, ..) on the setters of the row type.
    private void SetBasedWrite(Scope scope, InvocationExpressionSyntax call, IMethodSymbol shown)
    {
        if (shown.Name != Conventions.SetProperty
            || shown.ContainingType.TypeArguments is not [var row]
            || shown.ContainingType.ContainingNamespace?.ToDisplayString().StartsWith(Conventions.MapperNamespace, StringComparison.Ordinal) != true
            || call.ArgumentList.Arguments is not [{ Expression: LambdaExpressionSyntax { ExpressionBody: { } body } }, var value]
            || body.DescendantNodesAndSelf().OfType<MemberAccessExpressionSyntax>().LastOrDefault() is not { } member)
        {
            return;
        }

        var written = _evaluator.Evaluate(value.Expression, scope.Body.Model, scope.Frame);
        var name = member.Name.Identifier.Text;
        Emit(
            scope, call, EffectKind.Writes, $"{scope.Frame.Subject.Bound(row).Name}.{name}",
            written is ConstantValue ? written.ToString() : null);
    }

    private void EmitRows(Scope scope, SyntaxNode at, IEnumerable<RowChange> changes)
    {
        foreach (var change in changes)
        {
            Emit(scope, at, change.Kind, change.Row, null);
        }
    }

    private bool EffectPathCall(Scope scope, InvocationExpressionSyntax call, IMethodSymbol target, IMethodSymbol shown)
    {
        if (!_effectPaths.TryGet(shown.ContainingType.Name, shown.Name, out var path))
        {
            return false;
        }

        // Called from outside its decorators, the effect is the forwarding call inside the decorator, so it carries the gate's conditions.
        if (shown.ContainingType.TypeKind == TypeKind.Interface && Implementations(shown, scope.Run.Stack) is { Decorators.Count: > 0, Inside: false })
        {
            return true;
        }

        var name = path.TargetFromTypeArgument && target.TypeArguments.Length > 0
            ? target.TypeArguments[0].Name
            : $"{shown.ContainingType.Name}.{shown.Name}";
        Emit(scope, call, path.Kind, name, null);
        return true;
    }

    // ---------------------------------------------------------------- calls

    private void FollowCall(Scope scope, InvocationExpressionSyntax call, IMethodSymbol target, IMethodSymbol shown, int depth)
    {
        if (IsNoise(shown) || !TryOpen(scope, call, out var when, out _))
        {
            return;
        }

        // Platform code is walked only where it changes the state of a row: a method of a base class of a row type. Elsewhere
        // only what it calls back into is walked.
        var subject = SubjectOf(scope, MethodResolver.ReceiverOf(call.Expression), target) with
        {
            NewArguments = NewArguments(scope, call)
        };
        var arguments = _evaluator.BindArguments(call, target, scope.Body.Model, scope.Frame, 0);
        foreach (var (candidate, thisType) in Candidates(scope, call, target, shown))
        {
            if (!_index.TryGetBody(candidate, out var body))
            {
                continue;
            }

            var inside = subject with { Types = Merged(subject.Types, thisType) };
            if (!IsPlatform(body) || subject.Row is not null)
            {
                Walk(scope.Run, candidate, arguments, thisType, inside, scope.Via, when, depth + 1);
            }
            else
            {
                var platform = new Scope(
                    scope.Run, candidate, body, new Frame(thisType, inside), [.. scope.Via, ShortName(candidate)], when);
                ThroughPlatform(platform, depth, new HashSet<string>(StringComparer.Ordinal) { candidate });
            }
        }
    }

    private IReadOnlyDictionary<string, ITypeSymbol>? Merged(IReadOnlyDictionary<string, ITypeSymbol>? types, string? thisType)
    {
        if (thisType is null || _index.TypeArgumentsOf(thisType) is not { } own)
        {
            return types;
        }

        var merged = new Dictionary<string, ITypeSymbol>(own, StringComparer.Ordinal);
        foreach (var (name, type) in types ?? new Dictionary<string, ITypeSymbol>())
        {
            merged.TryAdd(name, type);
        }

        return merged;
    }

    // Code of the platform holds no business of its own. What it does to the module's data is listed all the same: the
    // set-based statements it runs on the rows its type parameters stand for, and what the methods of the walked class that
    // it calls back into do.
    private void ThroughPlatform(Scope platform, int depth, HashSet<string> seen)
    {
        var model = platform.Body.Model;
        foreach (var call in platform.Body.Node.DescendantNodes().OfType<InvocationExpressionSyntax>())
        {
            if (MethodResolver.TargetOf(call, model) is not { } target)
            {
                continue;
            }

            var shown = target.ReducedFrom ?? target;
            if (Conventions.SetBasedDeletes.Contains(shown.Name) || Conventions.SetBasedUpdates.Contains(shown.Name))
            {
                Emit(platform, call, EffectKind.BulkSql, shown.Name, null);
                SetBasedDelete(platform, call, shown);
            }

            SetBasedWrite(platform, call, target);
            CalledByPlatform(platform, call, target, depth, seen);
        }
    }

    private void CalledByPlatform(Scope platform, InvocationExpressionSyntax call, IMethodSymbol target, int depth, HashSet<string> seen)
    {
        var receiver = MethodResolver.ReceiverOf(call.Expression);
        var onItself = !target.IsStatic && receiver is null or ThisExpressionSyntax;
        var thisType = onItself ? platform.Frame.ThisType : null;
        var key = onItself
            ? _resolver.Resolve(target, call, thisType)
            : ProgramIndex.Key(target.ReducedFrom ?? target);
        if (key is null || !_index.TryGetBody(key, out var body) || !seen.Add(key) || !TryOpen(platform, call, out var when, out _))
        {
            return;
        }

        var subject = new Subject(null, false, Types: TypesAt(platform, receiver, target));
        if (IsPlatform(body))
        {
            var next = new Scope(
                platform.Run, key, body, new Frame(thisType, subject), [.. platform.Via, ShortName(key)], when);
            ThroughPlatform(next, depth, seen);
        }
        else if (onItself)
        {
            var unknown = new Value[body.Parameters.Count];
            Array.Fill(unknown, Value.Unknown);
            Walk(platform.Run, key, unknown, thisType, subject with { Types = Merged(subject.Types, thisType) }, platform.Via, when, depth + 1);
        }
    }

    private IEnumerable<(string Key, string? ThisType)> Candidates(Scope scope, InvocationExpressionSyntax call, IMethodSymbol target, IMethodSymbol shown)
    {
        if (shown.ContainingType.TypeKind == TypeKind.Interface)
        {
            return InterfaceCandidates(shown, scope.Run.Stack);
        }

        var receiver = MethodResolver.ConcreteTypeOf(MethodResolver.ReceiverOf(call.Expression), scope.Frame, scope.Body.Model);
        return _resolver.Resolve(target, call, receiver) is { } resolved ? [(resolved, receiver)] : [];
    }

    // The outermost decorator of an interface carries the business rule (a gate, a throttle) and is walked first. The
    // class behind it is walked from there, and in full: the recorder sees every listed call and row it makes of its own.
    private IEnumerable<(string Key, string? ThisType)> InterfaceCandidates(IMethodSymbol shown, HashSet<string> stack)
    {
        var (all, decorators, inside) = Implementations(shown, stack);

        if (decorators.Count > 0 && !inside)
        {
            return decorators.Select(i => (i.MethodKey, (string?)i.ConcreteType));
        }

        return all
            .Where(i => !stack.Contains(i.MethodKey) && !decorators.Contains(i))
            .Select(i => (i.MethodKey, (string?)i.ConcreteType));
    }

    private (List<Implementation> All, List<Implementation> Decorators, bool Inside) Implementations(IMethodSymbol shown, HashSet<string> stack)
    {
        var all = _index.ImplementationsOf(ProgramIndex.Key(shown)).ToList();
        var decorators = all.Where(i => _index.IsDecorator(i.ConcreteType)).ToList();
        return (all, decorators, decorators.Exists(i => stack.Contains(i.MethodKey)));
    }

    // ---------------------------------------------------------------- conditions

    // An error that is only named or compared is not produced there.
    private void Refusal(Scope scope, ExpressionSyntax error, string target, ISymbol member)
    {
        if (!IsOnlyRead(scope, error))
        {
            Emit(scope, error, EffectKind.Refuses, target, null, _index.Errors.Of(member));
        }
    }

    private static bool IsOnlyRead(Scope scope, ExpressionSyntax error)
    {
        var compared = error.Parent is BinaryExpressionSyntax comparison
                       && comparison.Kind() is SyntaxKind.EqualsExpression or SyntaxKind.NotEqualsExpression;

        return compared || error.Ancestors().OfType<InvocationExpressionSyntax>()
            .Any(call => scope.Body.Model.GetOperation(call) is INameOfOperation);
    }

    // Lists the effect when every condition on its way is open or satisfied. Returns its full condition, or null when it is closed.
    private List<Condition>? Emit(Scope scope, SyntaxNode at, EffectKind kind, string target, string? value, string? errorKey = null)
    {
        if (kind == EffectKind.Refuses && scope.Via.Any(scope.Run.Absorbing.Contains))
        {
            return null;
        }

        if (TryOpen(scope, at, out var when, out var because))
        {
            scope.Run.Effects.Add(new Effect(kind, target, value, when, scope.Via) { ErrorKey = errorKey });
            return when;
        }

        scope.Run.Suppressed.Add(new SuppressedEffect(kind, target, because!, ShortName(scope.Key)));
        return null;
    }

    private bool TryOpen(Scope scope, SyntaxNode at, out List<Condition> when, out string? because)
    {
        when = [.. scope.Inherited];
        because = null;
        var model = scope.Body.Model;
        foreach (var condition in PathConditions.Of(at, scope.Body.Node))
        {
            if (condition.Expression is null)
            {
                when.Add(new Condition(condition.Note!, false, true));
                continue;
            }

            var decided = _evaluator.Evaluate(condition.Expression, model, scope.Frame).AsBool();
            if (decided is null)
            {
                when.Add(new Condition(ConditionText.Reduced(condition.Expression, model, scope.Frame, _evaluator), !condition.Want, false));
            }
            else if (decided != condition.Want)
            {
                because = $"[{ConditionText.Compact(condition.Expression)}] is {(decided == true ? "true" : "false")}";
                return false;
            }
        }

        return true;
    }

    private sealed class Run
    {
        public List<Effect> Effects { get; } = [];

        public List<SuppressedEffect> Suppressed { get; } = [];

        public HashSet<string> Stack { get; } = new(StringComparer.Ordinal);

        /// <summary>The hops into a request handler whose response cannot carry a refusal back to the sender.</summary>
        public HashSet<string> Absorbing { get; } = new(StringComparer.Ordinal);

        public int Visits { get; set; }
    }

    private sealed record Scope(
        Run Run,
        string Key,
        MethodBody Body,
        Frame Frame,
        IReadOnlyList<string> Via,
        IReadOnlyList<Condition> Inherited);
}
