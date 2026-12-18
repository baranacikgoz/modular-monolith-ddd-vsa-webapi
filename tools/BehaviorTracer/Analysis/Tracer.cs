using BehaviorTracer.Model;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BehaviorTracer.Analysis;

/// <summary>
///     Walks an entry point down through everything it calls and lists what can happen: a refusal, a write, a raised
///     or published message and what its handlers do, a cross-module request, a database change, a call on the
///     effect path list. Every effect carries the full condition from the entry point down to it. An effect whose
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

    public Tracer(ProgramIndex index, EffectPathList effectPaths)
    {
        _index = index;
        _effectPaths = effectPaths;
        _resolver = new MethodResolver(index);
        _evaluator = new Evaluator(index, _resolver);
    }

    public BehaviorCard Trace(EntryPoint entry)
    {
        var run = new Run();
        if (_index.TryGetBody(entry.MethodKey, out var body))
        {
            var arguments = new Value[body.Parameters.Count];
            Array.Fill(arguments, Value.Unknown);
            Walk(run, entry.MethodKey, arguments, entry.ConcreteType ?? _index.DeclaringType(entry.MethodKey), [], [], 0);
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
        IReadOnlyList<string> via,
        IReadOnlyList<Condition> inherited,
        int depth,
        bool refusalsOnly = false)
    {
        if (depth > MaxDepth || run.Visits++ > MaxVisits || !_index.TryGetBody(key, out var body) || !run.Stack.Add(key))
        {
            return;
        }

        try
        {
            var frame = new Frame(thisType);
            for (var i = 0; i < body.Parameters.Count && i < arguments.Length; i++)
            {
                frame.Variables[body.Parameters[i]] = arguments[i];
            }

            var scope = new Scope(run, key, body, frame, [.. via, ShortName(key)], inherited, refusalsOnly);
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
                Write(scope, assignment, depth);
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

        Emit(scope, access, EffectKind.Refuses, $"{symbol.ContainingType.Name}.{access.Name}", null);
    }

    private void Write(Scope scope, AssignmentExpressionSyntax assignment, int depth)
    {
        var model = scope.Body.Model;
        if (model.GetSymbolInfo(assignment.Left).Symbol is not IPropertySymbol property
            || property.ContainingNamespace?.ToString()?.Contains(Conventions.DomainNamespacePart, StringComparison.Ordinal) != true)
        {
            return;
        }

        var written = _evaluator.Evaluate(assignment.Right, model, scope.Frame);
        var when = Emit(scope, assignment, EffectKind.Writes, $"{property.ContainingType.Name}.{property.Name}", written is ConstantValue ? written.ToString() : null);
        if (when is not null && property.SetMethod is { } setter)
        {
            var setterKey = ProgramIndex.Key(setter);
            Walk(scope.Run, setterKey, [written], MethodResolver.ConcreteTypeOf(MethodResolver.ReceiverOf(assignment.Left), scope.Frame, model), scope.Via, when, depth + 1, scope.RefusalsOnly);
        }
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
        if (!_index.TryGetBody(key, out var body) || IsPlatform(body) || IsNoise(group) || !TryOpen(scope, argument, out var when, out _))
        {
            return;
        }

        var arguments = new Value[body.Parameters.Count];
        Array.Fill(arguments, Value.Unknown);
        Walk(scope.Run, key, arguments, MethodResolver.ConcreteTypeOf(MethodResolver.ReceiverOf(argument.Expression), scope.Frame, scope.Body.Model), scope.Via, when, depth + 1, scope.RefusalsOnly);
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

        // A listed helper (a static class) is the effect itself and is not walked. A listed interface is walked only
        // down to its outermost decorator, so a gate in front of the effect still shows.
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

        Emit(scope, call, EffectKind.Refuses, $"{shown.ContainingType.Name}.{shown.Name}()", null);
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
        ITypeSymbol? messageType,
        ExpressionSyntax? argument,
        int depth)
    {
        var model = scope.Body.Model;
        var when = Emit(scope, call, kind, messageType?.Name ?? "?", null);
        if (when is null || messageType is null)
        {
            return;
        }

        var message = argument is null ? Value.Unknown : _evaluator.Evaluate(argument, model, scope.Frame);
        foreach (var handler in _index.HandlersOf(ProgramIndex.Key(messageType)))
        {
            Walk(scope.Run, handler.MethodKey, [message, Value.Unknown], handler.ConcreteType, Hop(scope, $"{verb} {messageType.Name}"), when, depth + 1, scope.RefusalsOnly);
        }
    }

    // A change of a collection the domain type owns (_photos.Remove) is a change of that aggregate.
    private void CollectionMutation(Scope scope, InvocationExpressionSyntax call, IMethodSymbol shown)
    {
        var model = scope.Body.Model;
        if (!Conventions.CollectionMutators.Contains(shown.Name)
            || shown.ContainingType.ContainingNamespace?.ToString() != "System.Collections.Generic"
            || call.Expression is not MemberAccessExpressionSyntax { Expression: var collection }
            || model.GetSymbolInfo(collection).Symbol is not (IFieldSymbol or IPropertySymbol)
            || !InDomainType(scope))
        {
            return;
        }

        Emit(scope, call, EffectKind.Mutates, $"{ConditionText.Compact(collection)}.{shown.Name}", null);
    }

    private static bool InDomainType(Scope scope)
    {
        var owner = scope.Body.Node.Ancestors().OfType<BaseTypeDeclarationSyntax>().FirstOrDefault();
        return owner is not null
               && scope.Body.Model.GetDeclaredSymbol(owner)?.ContainingNamespace?.ToString()?.Contains(Conventions.DomainNamespacePart, StringComparison.Ordinal) == true;
    }

    private void DatabaseChange(Scope scope, InvocationExpressionSyntax call, IMethodSymbol shown)
    {
        if (shown.ContainingType.Name == Conventions.DbSetType && shown.Name is "Add" or "AddRange" or "Remove" or "RemoveRange")
        {
            var inserts = shown.Name.StartsWith("Add", StringComparison.Ordinal);
            Emit(scope, call, inserts ? EffectKind.Inserts : EffectKind.Deletes, shown.ContainingType.TypeArguments[0].Name, null);
        }
        else if (Conventions.BulkSqlMethods.Contains(shown.Name))
        {
            Emit(scope, call, EffectKind.BulkSql, shown.Name, null);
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

        var arguments = _evaluator.BindArguments(call, target, scope.Body.Model, scope.Frame, 0);
        foreach (var (candidate, thisType, onlyRefusals) in Candidates(scope, call, target, shown))
        {
            if (_index.TryGetBody(candidate, out var body) && !IsPlatform(body))
            {
                Walk(scope.Run, candidate, arguments, thisType, scope.Via, when, depth + 1, onlyRefusals || scope.RefusalsOnly);
            }
        }
    }

    private IEnumerable<(string Key, string? ThisType, bool RefusalsOnly)> Candidates(Scope scope, InvocationExpressionSyntax call, IMethodSymbol target, IMethodSymbol shown)
    {
        if (shown.ContainingType.TypeKind == TypeKind.Interface)
        {
            return InterfaceCandidates(shown, scope.Run.Stack);
        }

        var receiver = MethodResolver.ConcreteTypeOf(MethodResolver.ReceiverOf(call.Expression), scope.Frame, scope.Body.Model);
        return _resolver.Resolve(target, call, receiver) is { } resolved ? [(resolved, receiver, false)] : [];
    }

    // The outermost decorator of an interface carries the business rule (a gate, a throttle) and is walked in full.
    // The class behind it is the effect itself: for a call on the effect path list it is walked only for the refusals
    // it can answer with, since what it sends or stores is the listed effect already.
    private IEnumerable<(string Key, string? ThisType, bool RefusalsOnly)> InterfaceCandidates(IMethodSymbol shown, HashSet<string> stack)
    {
        var (all, decorators, inside) = Implementations(shown, stack);
        var listed = _effectPaths.TryGet(shown.ContainingType.Name, shown.Name, out _);

        if (decorators.Count > 0 && !inside)
        {
            return decorators.Select(i => (i.MethodKey, (string?)i.ConcreteType, false));
        }

        return all
            .Where(i => !stack.Contains(i.MethodKey) && !decorators.Contains(i))
            .Select(i => (i.MethodKey, (string?)i.ConcreteType, listed));
    }

    private (List<Implementation> All, List<Implementation> Decorators, bool Inside) Implementations(IMethodSymbol shown, HashSet<string> stack)
    {
        var all = _index.ImplementationsOf(ProgramIndex.Key(shown)).ToList();
        var decorators = all.Where(i => _index.IsDecorator(i.ConcreteType)).ToList();
        return (all, decorators, decorators.Exists(i => stack.Contains(i.MethodKey)));
    }

    // ---------------------------------------------------------------- conditions

    // Lists the effect when every condition on its way is open or satisfied. Returns its full condition, or null when it is closed.
    private List<Condition>? Emit(Scope scope, SyntaxNode at, EffectKind kind, string target, string? value)
    {
        if (scope.RefusalsOnly && kind != EffectKind.Refuses)
        {
            return null;
        }

        if (TryOpen(scope, at, out var when, out var because))
        {
            scope.Run.Effects.Add(new Effect(kind, target, value, when, scope.Via));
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

        public int Visits { get; set; }
    }

    private sealed record Scope(
        Run Run,
        string Key,
        MethodBody Body,
        Frame Frame,
        IReadOnlyList<string> Via,
        IReadOnlyList<Condition> Inherited,
        bool RefusalsOnly);
}
