using BehaviorTracer.Model;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BehaviorTracer.Analysis;

/// <summary>
///     Evaluates the small part of C# that decides a branch from what the call site passes: constants and enum
///     members, parameters, locals that are never reassigned, objects built with their arguments, switch
///     expressions, conditionals, casts of built objects, and calls of methods whose whole body is one expression. Everything else is
///     <see cref="Value.Unknown" />. A condition with an unknown operand can still be decided by a known one
///     (<c>unknown &amp;&amp; false</c> is false), exactly as the language would.
/// </summary>
internal sealed class Evaluator(ProgramIndex index, MethodResolver resolver)
{
    private const int MaxDepth = 8;

    public Value Evaluate(ExpressionSyntax? expression, SemanticModel model, Frame frame, int depth = 0)
    {
        if (expression is null || depth > MaxDepth)
        {
            return Value.Unknown;
        }

        return expression switch
        {
            LiteralExpressionSyntax literal => EvaluateLiteral(literal, model),
            ParenthesizedExpressionSyntax parenthesized => Evaluate(parenthesized.Expression, model, frame, depth),
            PostfixUnaryExpressionSyntax postfix when postfix.IsKind(SyntaxKind.SuppressNullableWarningExpression) =>
                Evaluate(postfix.Operand, model, frame, depth),
            IdentifierNameSyntax or MemberAccessExpressionSyntax => EvaluateName(expression, model, frame, depth),
            PrefixUnaryExpressionSyntax prefix when prefix.IsKind(SyntaxKind.LogicalNotExpression) =>
                Negate(Evaluate(prefix.Operand, model, frame, depth)),
            BinaryExpressionSyntax binary => EvaluateBinary(binary, model, frame, depth),
            IsPatternExpressionSyntax isPattern => EvaluateIsPattern(isPattern, model, frame, depth),
            ConditionalExpressionSyntax conditional => EvaluateConditional(conditional, model, frame, depth),
            SwitchExpressionSyntax switchExpression => EvaluateSwitch(switchExpression, model, frame, depth),
            BaseObjectCreationExpressionSyntax creation => EvaluateCreation(creation, model, frame, depth),
            InvocationExpressionSyntax invocation => EvaluateInvocation(invocation, model, frame, depth),
            CastExpressionSyntax cast => Evaluate(cast.Expression, model, frame, depth) is var inner and (ObjectValue or ChoiceValue)
                ? inner
                : Value.Unknown,
            _ => Value.Unknown
        };
    }

    /// <summary>The value of each parameter of the called method, in its declaration order, for a call made with the given arguments.</summary>
    public Value[] BindArguments(InvocationExpressionSyntax call, IMethodSymbol target, SemanticModel model, Frame frame, int depth)
    {
        var original = target.ReducedFrom ?? target;
        var values = Unknowns(original);

        var offset = 0;
        if (target.ReducedFrom is not null && values.Length > 0)
        {
            values[0] = call.Expression is MemberAccessExpressionSyntax access
                ? Evaluate(access.Expression, model, frame, depth + 1)
                : Value.Unknown;
            offset = 1;
        }

        Bind(values, original, call.ArgumentList, offset, model, frame, depth);
        return values;
    }

    /// <summary>The same for a constructor, called with the arguments of the creation of an object.</summary>
    public Value[] BindArguments(BaseObjectCreationExpressionSyntax creation, IMethodSymbol constructor, SemanticModel model, Frame frame)
    {
        var values = Unknowns(constructor);
        if (creation.ArgumentList is { } list)
        {
            Bind(values, constructor, list, 0, model, frame, 0);
        }

        return values;
    }

    private static Value[] Unknowns(IMethodSymbol method)
    {
        var values = new Value[method.Parameters.Length];
        Array.Fill(values, Value.Unknown);
        return values;
    }

    private void Bind(Value[] values, IMethodSymbol method, ArgumentListSyntax list, int offset, SemanticModel model, Frame frame, int depth)
    {
        for (var i = 0; i < list.Arguments.Count; i++)
        {
            var argument = list.Arguments[i];
            var position = argument.NameColon is { } name
                ? IndexOfParameter(method, name.Name.Identifier.Text)
                : i + offset;
            if (position >= 0 && position < values.Length)
            {
                values[position] = Evaluate(argument.Expression, model, frame, depth + 1);
            }
        }
    }

    private static int IndexOfParameter(IMethodSymbol method, string name)
    {
        for (var i = 0; i < method.Parameters.Length; i++)
        {
            if (string.Equals(method.Parameters[i].Name, name, StringComparison.Ordinal))
            {
                return i;
            }
        }

        return -1;
    }

    private static Value EvaluateLiteral(LiteralExpressionSyntax literal, SemanticModel model)
    {
        if (literal.IsKind(SyntaxKind.NullLiteralExpression))
        {
            return Value.Null;
        }

        return model.GetConstantValue(literal) is { HasValue: true, Value: { } content }
            ? new ConstantValue(content, content.GetType().Name)
            : Value.Unknown;
    }

    private Value EvaluateName(ExpressionSyntax expression, SemanticModel model, Frame frame, int depth)
    {
        var symbol = model.GetSymbolInfo(expression).Symbol;
        switch (symbol)
        {
            case IFieldSymbol { ContainingType.TypeKind: TypeKind.Enum } member:
                return new ConstantValue(member.Name, ProgramIndex.Key(member.ContainingType));
            case IParameterSymbol parameter:
                return frame.Variables.GetValueOrDefault(parameter.Name) ?? Value.Unknown;
            case ILocalSymbol local:
                return EvaluateLocal(local, model, frame, depth);
        }

        if (expression is MemberAccessExpressionSyntax access && symbol is IPropertySymbol or IFieldSymbol)
        {
            var receiver = Evaluate(access.Expression, model, frame, depth + 1);
            if (receiver is ObjectValue owner && owner.Properties.TryGetValue(access.Name.Identifier.Text, out var property))
            {
                return property;
            }
        }

        return symbol is IFieldSymbol { IsConst: true } && model.GetConstantValue(expression) is { HasValue: true, Value: { } constant }
            ? new ConstantValue(constant, constant.GetType().Name)
            : Value.Unknown;
    }

    private Value EvaluateLocal(ILocalSymbol local, SemanticModel model, Frame frame, int depth)
    {
        if (frame.Locals.TryGetValue(local.Name, out var cached))
        {
            return cached;
        }

        // Marked first, so a local that reads itself terminates as unknown.
        frame.Locals[local.Name] = Value.Unknown;
        if (local.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() is not VariableDeclaratorSyntax { Initializer: { } initializer } declarator
            || IsReassigned(declarator, local, model))
        {
            return Value.Unknown;
        }

        var value = Evaluate(initializer.Value, model, frame, depth + 1);
        frame.Locals[local.Name] = value;
        return value;
    }

    private static bool IsReassigned(VariableDeclaratorSyntax declarator, ILocalSymbol local, SemanticModel model)
    {
        var scope = declarator.Ancestors().FirstOrDefault(a => a is MethodDeclarationSyntax or AccessorDeclarationSyntax or LocalFunctionStatementSyntax);
        return scope is not null
               && scope.DescendantNodes().OfType<AssignmentExpressionSyntax>().Any(assignment =>
                   assignment.Left is IdentifierNameSyntax name
                   && string.Equals(name.Identifier.Text, local.Name, StringComparison.Ordinal)
                   && SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name).Symbol, local));
    }

    private static Value Negate(Value value) => value.AsBool() is { } content ? Value.Of(!content) : Value.Unknown;

    private Value EvaluateBinary(BinaryExpressionSyntax binary, SemanticModel model, Frame frame, int depth)
    {
        switch (binary.Kind())
        {
            case SyntaxKind.LogicalAndExpression:
                return And(Evaluate(binary.Left, model, frame, depth).AsBool(), Evaluate(binary.Right, model, frame, depth).AsBool());
            case SyntaxKind.LogicalOrExpression:
                return Or(Evaluate(binary.Left, model, frame, depth).AsBool(), Evaluate(binary.Right, model, frame, depth).AsBool());
            case SyntaxKind.EqualsExpression or SyntaxKind.NotEqualsExpression:
                var equal = AreEqual(Evaluate(binary.Left, model, frame, depth), Evaluate(binary.Right, model, frame, depth));
                return equal is null ? Value.Unknown : Value.Of(equal.Value == binary.IsKind(SyntaxKind.EqualsExpression));
            default:
                return Value.Unknown;
        }
    }

    private static Value And(bool? left, bool? right)
    {
        if (left == false || right == false)
        {
            return Value.Of(false);
        }

        return left == true && right == true ? Value.Of(true) : Value.Unknown;
    }

    private static Value Or(bool? left, bool? right)
    {
        if (left == true || right == true)
        {
            return Value.Of(true);
        }

        return left == false && right == false ? Value.Of(false) : Value.Unknown;
    }

    private static bool? AreEqual(Value left, Value right)
    {
        if (left is ConstantValue a && right is ConstantValue b)
        {
            if (a.Content is null || b.Content is null)
            {
                return a.Content is null && b.Content is null;
            }

            return string.Equals(a.TypeName, b.TypeName, StringComparison.Ordinal) ? Equals(a.Content, b.Content) : null;
        }

        var objectAgainstNull = (left is ObjectValue { MaybeNull: false } && right is ConstantValue { Content: null })
                                || (right is ObjectValue { MaybeNull: false } && left is ConstantValue { Content: null });
        return objectAgainstNull ? false : null;
    }

    private static bool? IsNull(Value value) => value switch
    {
        ConstantValue constant => constant.Content is null,
        ObjectValue { MaybeNull: false } => false,
        ChoiceValue choice when choice.Choices.All(c => !c.Object.MaybeNull) => false,
        _ => null
    };

    private Value EvaluateIsPattern(IsPatternExpressionSyntax isPattern, SemanticModel model, Frame frame, int depth)
    {
        var matched = Match(isPattern.Pattern, Evaluate(isPattern.Expression, model, frame, depth), model, frame, depth);
        return matched is { } result ? Value.Of(result) : Value.Unknown;
    }

    private bool? Match(PatternSyntax pattern, Value value, SemanticModel model, Frame frame, int depth)
    {
        switch (pattern)
        {
            case ConstantPatternSyntax { Expression: LiteralExpressionSyntax literal } when literal.IsKind(SyntaxKind.NullLiteralExpression):
                return IsNull(value);
            case ConstantPatternSyntax constant:
                return AreEqual(value, Evaluate(constant.Expression, model, frame, depth + 1));
            case UnaryPatternSyntax negated when negated.IsKind(SyntaxKind.NotPattern):
                return Match(negated.Pattern, value, model, frame, depth) is { } inner ? !inner : null;
            case RecursivePatternSyntax { Type: null, PositionalPatternClause: null, PropertyPatternClause.Subpatterns.Count: 0 }:
                return IsNull(value) is { } isNull ? !isNull : null;
            case DiscardPatternSyntax:
                return true;
            case BinaryPatternSyntax binary:
                return MatchBinary(binary, value, model, frame, depth);
            default:
                return null;
        }
    }

    private bool? MatchBinary(BinaryPatternSyntax pattern, Value value, SemanticModel model, Frame frame, int depth)
    {
        var left = Match(pattern.Left, value, model, frame, depth);
        var right = Match(pattern.Right, value, model, frame, depth);
        if (pattern.IsKind(SyntaxKind.OrPattern))
        {
            if (left == true || right == true)
            {
                return true;
            }

            return left == false && right == false ? false : null;
        }

        if (left == false || right == false)
        {
            return false;
        }

        return left == true && right == true ? true : null;
    }

    private Value EvaluateConditional(ConditionalExpressionSyntax conditional, SemanticModel model, Frame frame, int depth)
    {
        var condition = Evaluate(conditional.Condition, model, frame, depth).AsBool();
        if (condition == true)
        {
            return Evaluate(conditional.WhenTrue, model, frame, depth);
        }

        if (condition == false)
        {
            return Evaluate(conditional.WhenFalse, model, frame, depth);
        }

        var whenTrue = Evaluate(conditional.WhenTrue, model, frame, depth);
        var whenFalse = Evaluate(conditional.WhenFalse, model, frame, depth);
        if (whenTrue is ObjectValue built && whenFalse is ConstantValue { Content: null })
        {
            return built with { MaybeNull = true };
        }

        if (whenFalse is ObjectValue builtElse && whenTrue is ConstantValue { Content: null })
        {
            return builtElse with { MaybeNull = true };
        }

        if (whenTrue is (ObjectValue or ChoiceValue) && whenFalse is (ObjectValue or ChoiceValue))
        {
            var text = ConditionText.Reduced(conditional.Condition, model, frame, this);
            return OneOf([(whenTrue, new Condition(text, false, false)), (whenFalse, new Condition(text, true, false))]);
        }

        return AreEqual(whenTrue, whenFalse) == true ? whenTrue : Value.Unknown;
    }

    // Objects of one type are one object of that type, of which only what they agree on is known. Objects of several types
    // are kept apart, each with what picks it.
    private static Value OneOf(IReadOnlyList<(Value Value, Condition When)> options)
    {
        var choices = options
            .SelectMany(option => option.Value switch
            {
                ObjectValue built => [new Choice(built, [option.When])],
                ChoiceValue nested => nested.Choices.Select(c => c with { When = [option.When, .. c.When] }),
                _ => []
            })
            .ToList();

        var first = choices[0].Object;
        if (!choices.TrueForAll(c => SymbolEqualityComparer.Default.Equals(c.Object.Type, first.Type)))
        {
            return new ChoiceValue(choices);
        }

        var agreed = first.Properties
            .Where(p => choices.TrueForAll(c => c.Object.Properties.TryGetValue(p.Key, out var other) && AreEqual(p.Value, other) == true))
            .ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal);
        return new ObjectValue(first.Type, agreed, choices.Exists(c => c.Object.MaybeNull));
    }

    private Value EvaluateSwitch(SwitchExpressionSyntax switchExpression, SemanticModel model, Frame frame, int depth)
    {
        var governing = Evaluate(switchExpression.GoverningExpression, model, frame, depth);
        if (governing is UnknownValue)
        {
            return ObjectsOfTheArms(switchExpression, model, frame, depth);
        }

        foreach (var arm in switchExpression.Arms)
        {
            var matched = Match(arm.Pattern, governing, model, frame, depth);
            if (matched == false)
            {
                continue;
            }

            return matched == true && arm.WhenClause is null ? Evaluate(arm.Expression, model, frame, depth) : Value.Unknown;
        }

        return Value.Unknown;
    }

    // A switch that cannot be decided still answers with one of the objects its arms build, when every arm that answers does.
    private Value ObjectsOfTheArms(SwitchExpressionSyntax switchExpression, SemanticModel model, Frame frame, int depth)
    {
        var governing = ConditionText.Compact(switchExpression.GoverningExpression);
        var options = switchExpression.Arms
            .Where(arm => arm.Expression is not ThrowExpressionSyntax)
            .Select(arm => (
                Value: Evaluate(arm.Expression, model, frame, depth + 1),
                When: new Condition($"{governing} is {ConditionText.Compact(arm.Pattern)}", false, true)))
            .ToList();

        return options.Count > 0 && options.TrueForAll(o => o.Value is ObjectValue or ChoiceValue) ? OneOf(options) : Value.Unknown;
    }

    private Value EvaluateCreation(BaseObjectCreationExpressionSyntax creation, SemanticModel model, Frame frame, int depth)
    {
        if (model.GetTypeInfo(creation).Type is not { } type)
        {
            return Value.Unknown;
        }

        var properties = new Dictionary<string, Value>(StringComparer.Ordinal);
        if (model.GetSymbolInfo(creation).Symbol is IMethodSymbol constructor && creation.ArgumentList is { } arguments)
        {
            for (var i = 0; i < arguments.Arguments.Count; i++)
            {
                var argument = arguments.Arguments[i];
                var name = argument.NameColon?.Name.Identifier.Text ?? (i < constructor.Parameters.Length ? constructor.Parameters[i].Name : null);
                Put(properties, name, Evaluate(argument.Expression, model, frame, depth + 1));
            }
        }

        foreach (var item in creation.Initializer?.Expressions ?? [])
        {
            if (item is AssignmentExpressionSyntax { Left: IdentifierNameSyntax member } assignment)
            {
                Put(properties, member.Identifier.Text, Evaluate(assignment.Right, model, frame, depth + 1));
            }
        }

        return new ObjectValue(type, properties, MaybeNull: false);
    }

    // A constructor parameter named in camel case stands for the property of the same name in Pascal case.
    private static void Put(Dictionary<string, Value> properties, string? name, Value value)
    {
        if (name is null)
        {
            return;
        }

        properties[name] = value;
        properties[char.ToUpperInvariant(name[0]) + name[1..]] = value;
    }

    private Value EvaluateInvocation(InvocationExpressionSyntax call, SemanticModel model, Frame frame, int depth)
    {
        var receiverType = MethodResolver.ConcreteTypeOf(MethodResolver.ReceiverOf(call.Expression), frame, model);
        if (MethodResolver.TargetOf(call, model) is not { } target
            || resolver.Resolve(target, MethodResolver.ReceiverOf(call.Expression), receiverType) is not { } resolved
            || !index.TryGetBody(resolved, out var body)
            || body.Node is not MethodDeclarationSyntax declaration
            || SingleExpressionOf(declaration) is not { } expression)
        {
            return Value.Unknown;
        }

        var arguments = BindArguments(call, target, model, frame, depth);
        var callee = new Frame(receiverType);
        for (var i = 0; i < arguments.Length && i < body.Parameters.Count; i++)
        {
            callee.Variables[body.Parameters[i]] = arguments[i];
        }

        return Evaluate(expression, body.Model, callee, depth + 1);
    }

    private static ExpressionSyntax? SingleExpressionOf(MethodDeclarationSyntax declaration)
    {
        if (declaration.ExpressionBody is { } arrow)
        {
            return arrow.Expression;
        }

        return declaration.Body is { Statements: [ReturnStatementSyntax single] } ? single.Expression : null;
    }
}
