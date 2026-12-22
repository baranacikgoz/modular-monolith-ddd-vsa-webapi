using BehaviorTracer.Model;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace BehaviorTracer.Analysis;

/// <summary>
///     Walks an entry point down through everything it calls and lists what can happen: a refusal, a write, a raised
///     or published message and what its handlers do, a cross-module request, a database change and the rows that
///     follow from it by the persistence model, a call on a way out of the system. Every effect carries the full condition from the entry point down to it. An effect whose
///     condition the call site has already decided false is not listed as an effect; it is listed as suppressed with
///     the condition that closed it.
/// </summary>
internal sealed class Tracer
{
    private const int MaxDepth = 14;
    private const int MaxVisits = 40_000;

    private readonly ProgramIndex _index;
    private readonly OutboundMarks _marks;
    private readonly MethodResolver _resolver;
    private readonly Evaluator _evaluator;
    private readonly Subjects _subjects;
    private readonly EffectLog _log;
    private readonly StateWrites _writes;
    private readonly PlatformWalk _platform;

    public Tracer(ProgramIndex index, OutboundMarks marks)
    {
        _index = index;
        _marks = marks;
        _resolver = new MethodResolver(index);
        _evaluator = new Evaluator(index, _resolver);
        _subjects = new Subjects(index, new Newness(index));
        _log = new EffectLog(_evaluator);
        _writes = new StateWrites(index, _evaluator, _subjects, _log);
        _platform = new PlatformWalk(index, _resolver, _subjects, _writes, _log);
    }

    public BehaviorCard Trace(EntryPoint entry)
    {
        var run = new TraceRun();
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

    private static bool IsNoise(IMethodSymbol method) =>
        Conventions.NoiseTypeSuffixes.Any(suffix => method.ContainingType.Name.EndsWith(suffix, StringComparison.Ordinal));

    private static IReadOnlyList<string> Hop(TraceScope scope, string label) => [.. scope.Via, label];

    private void Walk(
        TraceRun run,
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

            var scope = new TraceScope(run, key, body, frame, [.. via, TraceScope.ShortName(key)], inherited);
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

    private void Visit(TraceScope scope, SyntaxNode node, int depth)
    {
        switch (node)
        {
            case MemberAccessExpressionSyntax access:
                RefusalByMember(scope, access);
                break;
            case AssignmentExpressionSyntax assignment:
                Follow(scope.Run, _writes.Assignment(scope, assignment), depth);
                break;
            case PrefixUnaryExpressionSyntax step when StateWrites.IsStep(step):
                Follow(scope.Run, _writes.Write(scope, step, step.Operand, null), depth);
                break;
            case PostfixUnaryExpressionSyntax step when StateWrites.IsStep(step):
                Follow(scope.Run, _writes.Write(scope, step, step.Operand, null), depth);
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

    private void Follow(TraceRun run, IEnumerable<TraceStep> steps, int depth)
    {
        foreach (var step in steps)
        {
            Walk(run, step.Key, step.Arguments, step.ThisType, step.Subject, step.Via, step.When, depth + 1);
        }
    }

    // ---------------------------------------------------------------- effects

    private void RefusalByMember(TraceScope scope, MemberAccessExpressionSyntax access)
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

    // The constructor of a row type is part of what writes the row.
    private void Construction(TraceScope scope, BaseObjectCreationExpressionSyntax creation, int depth)
    {
        var model = scope.Body.Model;
        if (model.GetSymbolInfo(creation).Symbol is not IMethodSymbol constructor
            || !_index.Persistence.IsRow(constructor.ContainingType)
            || !_index.TryGetBody(ProgramIndex.Key(constructor), out _)
            || !_log.TryOpen(scope, creation, out var when, out _))
        {
            return;
        }

        Walk(
            scope.Run, ProgramIndex.Key(constructor), _evaluator.BindArguments(creation, constructor, model, scope.Frame),
            ProgramIndex.Key(constructor.ContainingType), new Subject(constructor.ContainingType, true), scope.Via, when, depth + 1);
    }

    // A method group passed as a delegate (Tap(business.RemovePhoto)) is a call: the work happens inside the helper that receives it.
    private void FollowMethodGroup(TraceScope scope, ArgumentSyntax argument, int depth)
    {
        if (argument.Expression is not (IdentifierNameSyntax or MemberAccessExpressionSyntax)
            || scope.Body.Model.GetSymbolInfo(argument.Expression).Symbol is not IMethodSymbol group)
        {
            return;
        }

        if (IsNoise(group) || !_log.TryOpen(scope, argument, out var when, out _))
        {
            return;
        }

        var receiver = MethodResolver.ReceiverOf(argument.Expression);
        var subject = _subjects.SubjectOf(scope, receiver, group);
        foreach (var (candidate, thisType) in Candidates(scope, receiver, group))
        {
            if (_index.TryGetBody(candidate, out var body))
            {
                var arguments = new Value[body.Parameters.Count];
                Array.Fill(arguments, Value.Unknown);
                Enter(scope, candidate, body, arguments, thisType, subject, when, depth);
            }
        }
    }

    private void Invocation(TraceScope scope, InvocationExpressionSyntax call, int depth)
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

        _writes.CollectionMutation(scope, call, shown);
        _writes.DatabaseChange(scope, call, shown);

        // A listed helper (a static class) is the effect itself and is not walked. A listed interface is walked through its
        // outermost decorator, so a gate in front of the effect still shows.
        if (OutboundCall(scope, call, target, shown) && shown.ContainingType.TypeKind != TypeKind.Interface)
        {
            return;
        }

        FollowCall(scope, call, target, shown, depth);
    }

    private bool RefusalByFactory(TraceScope scope, InvocationExpressionSyntax call, IMethodSymbol shown)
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

    private bool PublishMessage(TraceScope scope, InvocationExpressionSyntax call, IMethodSymbol shown, int depth)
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
    private bool ListedMessage(TraceScope scope, InvocationExpressionSyntax call, IMethodSymbol target, IMethodSymbol shown, int depth)
    {
        if (!_marks.TryGet(shown, out var kind)
            || kind is not (EffectKind.Publishes or EffectKind.Requests)
            || call.ArgumentList.Arguments.Count == 0
            || shown.Parameters.Length == 0)
        {
            return false;
        }

        var verb = kind == EffectKind.Publishes ? "publishes" : "requests";

        // Publish<T>(object values) names the message by its type argument: the argument only carries what fills it.
        if (target.IsGenericMethod && shown.Parameters[0].Type.SpecialType == SpecialType.System_Object)
        {
            FollowMessage(scope, call, kind, verb, target.TypeArguments[0], null, depth);
            return true;
        }

        var argument = call.ArgumentList.Arguments[0].Expression;
        FollowMessage(scope, call, kind, verb, scope.Body.Model.GetTypeInfo(argument).Type, argument, depth);
        return true;
    }

    // The effect itself, then every handler of the message, walked with the message exactly as it is built here.
    private void FollowMessage(
        TraceScope scope,
        InvocationExpressionSyntax call,
        EffectKind kind,
        string verb,
        ITypeSymbol? declared,
        ExpressionSyntax? argument,
        int depth)
    {
        foreach (var (type, message, picked) in Messages(scope, declared, argument))
        {
            var when = _log.Emit(scope with { Inherited = [.. scope.Inherited, .. picked] }, call, kind, type?.Name ?? "?", null);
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
        TraceScope scope, ITypeSymbol? declared, ExpressionSyntax? argument)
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

    private bool OutboundCall(TraceScope scope, InvocationExpressionSyntax call, IMethodSymbol target, IMethodSymbol shown)
    {
        if (!_marks.TryGet(shown, out var kind))
        {
            return false;
        }

        // Called from outside its decorators, the effect is the forwarding call inside the decorator, so it carries the gate's conditions.
        if (shown.ContainingType.TypeKind == TypeKind.Interface && Implementations(shown, scope.Run.Stack) is { Decorators.Count: > 0, Inside: false })
        {
            return true;
        }

        var name = kind == EffectKind.Upserts && target.TypeArguments.Length > 0
            ? target.TypeArguments[0].Name
            : $"{shown.ContainingType.Name}.{shown.Name}";
        _log.Emit(scope, call, kind, name, null);
        return true;
    }

    // ---------------------------------------------------------------- calls

    private void FollowCall(TraceScope scope, InvocationExpressionSyntax call, IMethodSymbol target, IMethodSymbol shown, int depth)
    {
        if (IsNoise(shown) || !_log.TryOpen(scope, call, out var when, out _))
        {
            return;
        }

        var subject = _subjects.SubjectOf(scope, MethodResolver.ReceiverOf(call.Expression), target) with
        {
            NewArguments = _subjects.NewArguments(scope, call)
        };
        var arguments = _evaluator.BindArguments(call, target, scope.Body.Model, scope.Frame, 0);
        foreach (var (candidate, thisType) in Candidates(scope, MethodResolver.ReceiverOf(call.Expression), target))
        {
            if (_index.TryGetBody(candidate, out var body))
            {
                Enter(scope, candidate, body, arguments, thisType, subject, when, depth);
            }
        }
    }

    // Platform code is walked in full only where it changes the state of a row: a method of a base class of a row type.
    // Elsewhere only what it does to the module's data and what it calls back into counts.
    private void Enter(
        TraceScope scope,
        string key,
        MethodBody body,
        Value[] arguments,
        string? thisType,
        Subject subject,
        IReadOnlyList<Condition> when,
        int depth)
    {
        var inside = subject with { Types = _subjects.Merged(subject.Types, thisType) };
        if (!PlatformWalk.IsPlatform(body) || subject.Row is not null)
        {
            Walk(scope.Run, key, arguments, thisType, inside, scope.Via, when, depth + 1);
            return;
        }

        var platform = new TraceScope(
            scope.Run, key, body, new Frame(thisType, inside), [.. scope.Via, TraceScope.ShortName(key)], when);
        Follow(scope.Run, _platform.Through(platform, new HashSet<string>(StringComparer.Ordinal) { key }), depth);
    }

    // An extension method named through its receiver is declared under its static form.
    private IEnumerable<(string Key, string? ThisType)> Candidates(TraceScope scope, ExpressionSyntax? receiver, IMethodSymbol target)
    {
        var shown = target.ReducedFrom ?? target;
        if (shown.ContainingType.TypeKind == TypeKind.Interface)
        {
            return InterfaceCandidates(shown, scope.Run.Stack);
        }

        var concrete = MethodResolver.ConcreteTypeOf(receiver, scope.Frame, scope.Body.Model);
        if (_resolver.Resolve(target, receiver, concrete) is { } resolved)
        {
            return [(resolved, concrete)];
        }

        return concrete is null
            ? _resolver.Overrides(target, DeclaredTypeOf(scope, receiver, target)).Select(i => (i.MethodKey, (string?)i.ConcreteType))
            : [];
    }

    // The narrowest class the code names for the object. A call on this inside a body is on the class that declares the body.
    private string DeclaredTypeOf(TraceScope scope, ExpressionSyntax? receiver, IMethodSymbol target)
    {
        if (receiver is null or ThisExpressionSyntax)
        {
            return _index.DeclaringType(scope.Key) ?? ProgramIndex.Key(target.ContainingType);
        }

        return ProgramIndex.Key(
            scope.Body.Model.GetTypeInfo(receiver).Type is INamedTypeSymbol { TypeKind: TypeKind.Class } type ? type : target.ContainingType);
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
    private void Refusal(TraceScope scope, ExpressionSyntax error, string target, ISymbol member)
    {
        if (!IsOnlyRead(scope, error))
        {
            _log.Emit(scope, error, EffectKind.Refuses, target, null, _index.Errors.Of(member));
        }
    }

    private static bool IsOnlyRead(TraceScope scope, ExpressionSyntax error)
    {
        var compared = error.Parent is BinaryExpressionSyntax comparison
                       && comparison.Kind() is SyntaxKind.EqualsExpression or SyntaxKind.NotEqualsExpression;

        return compared || error.Ancestors().OfType<InvocationExpressionSyntax>()
            .Any(call => scope.Body.Model.GetOperation(call) is INameOfOperation);
    }
}
