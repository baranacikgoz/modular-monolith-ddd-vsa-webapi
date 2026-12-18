using BehaviorTracer.Model;
using Microsoft.CodeAnalysis;

namespace BehaviorTracer.Analysis;

/// <summary>Lists an effect under the full condition that leads to it, or as suppressed under the one that closes it.</summary>
internal sealed class EffectLog(Evaluator evaluator)
{
    // Lists the effect when every condition on its way is open or satisfied. Returns its full condition, or null when it is closed.
    public List<Condition>? Emit(TraceScope scope, SyntaxNode at, EffectKind kind, string target, string? value, string? errorKey = null)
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

        scope.Run.Suppressed.Add(new SuppressedEffect(kind, target, because!, TraceScope.ShortName(scope.Key)));
        return null;
    }

    public bool TryOpen(TraceScope scope, SyntaxNode at, out List<Condition> when, out string? because)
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

            var decided = evaluator.Evaluate(condition.Expression, model, scope.Frame).AsBool();
            if (decided is null)
            {
                when.Add(new Condition(ConditionText.Reduced(condition.Expression, model, scope.Frame, evaluator), !condition.Want, false));
            }
            else if (decided != condition.Want)
            {
                because = $"[{ConditionText.Compact(condition.Expression)}] is {(decided == true ? "true" : "false")}";
                return false;
            }
        }

        return true;
    }
}
