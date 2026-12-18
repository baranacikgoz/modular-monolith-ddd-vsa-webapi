using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ReferenceGenerators.Settings;

/// <summary>A rule of a validator and the setting it is about.</summary>
internal sealed record PathRule(string Path, RuleEntry Rule);

/// <summary>
///     What a rule chain of a validator is about: one value (<c>RuleFor</c>) or every item of a list (<c>RuleForEach</c>). The
///     two differ in the path of the settings a nested validator checks, so each says its own.
/// </summary>
internal abstract record RuleSubject(string Path)
{
    /// <summary>True when the rules apply to every item of the list at <see cref="Path" />.</summary>
    public abstract bool Each { get; }

    /// <summary>What a path inside a validator handed to this subject starts with.</summary>
    public abstract string ChildPrefix { get; }
}

internal sealed record SingleValue(string Path) : RuleSubject(Path)
{
    public override bool Each => false;

    public override string ChildPrefix => Path + ".";
}

internal sealed record EachItem(string Path) : RuleSubject(Path)
{
    public override bool Each => true;

    public override string ChildPrefix => Path + "[].";
}

/// <summary>
///     Reads the rules out of a FluentValidation validator class: every <c>RuleFor(x =&gt; x.Setting)</c> chain, the call that
///     states the rule, the message that says it in words, the condition it holds under, and the validators it hands a
///     nested setting to. The text of each call is kept as written.
/// </summary>
internal static class ValidatorRules
{
    // The calls that open a rule chain, and what each says its rules are about.
    private static readonly Dictionary<string, Func<string, RuleSubject>> _roots = new(StringComparer.Ordinal)
    {
        ["RuleFor"] = path => new SingleValue(path),
        ["RuleForEach"] = path => new EachItem(path)
    };

    // Calls that shape the report of a failure and state no rule of their own.
    private static readonly HashSet<string> _notRules = new(StringComparer.Ordinal)
    {
        "WithName", "WithErrorCode", "OverridePropertyName", "WithState", "WithSeverity", "Cascade", "WithMessage", "When", "Unless"
    };

    public static IReadOnlyList<PathRule> Of(TypeDeclarationSyntax validator, OptionsSource source)
    {
        return Collect(validator, source, string.Empty, [validator.Identifier.Text]);
    }

    private static List<PathRule> Collect(SyntaxNode validator, OptionsSource source, string prefix, HashSet<string> visiting)
    {
        var rules = new List<PathRule>();

        foreach (var call in validator.DescendantNodes().OfType<InvocationExpressionSyntax>())
        {
            if (call.Expression is not IdentifierNameSyntax name)
            {
                continue;
            }

            if (name.Identifier.Text == "Include")
            {
                rules.AddRange(Nested(call.ArgumentList.Arguments.FirstOrDefault()?.Expression, source, prefix, visiting));
            }
            else if (_roots.TryGetValue(name.Identifier.Text, out var subjectOf))
            {
                var path = prefix + PathOf(call.ArgumentList.Arguments.FirstOrDefault()?.Expression);
                rules.AddRange(Chain(call, subjectOf(path), source, visiting));
            }
        }

        return rules;
    }

    private static List<PathRule> Chain(InvocationExpressionSyntax root, RuleSubject subject, OptionsSource source, HashSet<string> visiting)
    {
        var blockCondition = BlockCondition(root);
        var entries = new List<PathRule>();
        var chainRules = new List<int>();
        var chainCondition = new List<string>();

        foreach (var call in CallsAfter(root))
        {
            var method = ((MemberAccessExpressionSyntax)call.Expression).Name.Identifier.Text;
            var argument = call.ArgumentList.Arguments.FirstOrDefault()?.Expression;

            switch (method)
            {
                case "WithMessage" when chainRules.Count > 0:
                    entries[chainRules[^1]] = entries[chainRules[^1]] with { Rule = entries[chainRules[^1]].Rule with { Message = TextOf(argument) } };
                    break;
                case "When" or "Unless":
                    chainCondition.Add(method == "Unless" ? $"unless {TextOf(argument)}" : TextOf(argument));
                    break;
                case "SetValidator":
                    entries.Add(new PathRule(subject.Path, new RuleEntry(Compact($"{method}{call.ArgumentList}"), null, null, subject.Each)));
                    chainRules.Add(entries.Count - 1);
                    entries.AddRange(Nested(argument, source, subject.ChildPrefix, visiting));
                    break;
                default:
                    if (!_notRules.Contains(method))
                    {
                        entries.Add(new PathRule(subject.Path, new RuleEntry(Compact($"{method}{call.ArgumentList}"), null, null, subject.Each)));
                        chainRules.Add(entries.Count - 1);
                    }

                    break;
            }
        }

        var when = string.Join(" and ", chainCondition.Concat(blockCondition));
        return when.Length == 0
            ? entries
            : entries.Select(e => e with { Rule = e.Rule with { When = e.Rule.When is null ? when : $"{e.Rule.When} and {when}" } }).ToList();
    }

    private static List<PathRule> Nested(ExpressionSyntax? argument, OptionsSource source, string prefix, HashSet<string> visiting)
    {
        if (argument is not ObjectCreationExpressionSyntax creation
            || source.ValidatorNamed(creation.Type.ToString()) is not { } nested
            || !visiting.Add(nested.Identifier.Text))
        {
            return [];
        }

        var rules = Collect(nested, source, prefix, visiting);
        visiting.Remove(nested.Identifier.Text);
        return rules;
    }

    // The calls chained onto a RuleFor, in the order they are written.
    private static List<InvocationExpressionSyntax> CallsAfter(InvocationExpressionSyntax root)
    {
        var calls = new List<InvocationExpressionSyntax>();
        SyntaxNode current = root;
        while (current.Parent is MemberAccessExpressionSyntax { Parent: InvocationExpressionSyntax next } member && member.Expression == current)
        {
            calls.Add(next);
            current = next;
        }

        return calls;
    }

    // A group of rules inside When(condition, () => { ... }) holds under that condition.
    private static List<string> BlockCondition(SyntaxNode root)
    {
        return root.Ancestors()
            .OfType<InvocationExpressionSyntax>()
            .Where(call => call.Expression is IdentifierNameSyntax { Identifier.Text: "When" or "Unless" } && call.ArgumentList.Arguments.Count >= 2)
            .Select(call => ((IdentifierNameSyntax)call.Expression).Identifier.Text == "Unless"
                ? $"unless {TextOf(call.ArgumentList.Arguments[0].Expression)}"
                : TextOf(call.ArgumentList.Arguments[0].Expression))
            .ToList();
    }

    // x => x.A.B is the setting A.B. Anything else is named by its text.
    private static string PathOf(ExpressionSyntax? argument)
    {
        if (argument is not LambdaExpressionSyntax { Body: ExpressionSyntax body })
        {
            return argument is null ? string.Empty : Compact(argument.ToString());
        }

        var segments = new List<string>();
        var current = body;
        while (current is PostfixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.SuppressNullableWarningExpression } suppressed)
        {
            current = suppressed.Operand;
        }

        while (current is MemberAccessExpressionSyntax member)
        {
            segments.Insert(0, member.Name.Identifier.Text);
            current = member.Expression;
        }

        return current is IdentifierNameSyntax && segments.Count > 0 ? string.Join('.', segments) : Compact(body.ToString());
    }

    private static string TextOf(ExpressionSyntax? expression)
    {
        return expression switch
        {
            null => string.Empty,
            LiteralExpressionSyntax { Token.Value: string text } => text,
            LambdaExpressionSyntax { Body: ExpressionSyntax body } => Compact(body.ToString()),
            _ => Compact(expression.ToString())
        };
    }

    private static string Compact(string text) => string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
}
