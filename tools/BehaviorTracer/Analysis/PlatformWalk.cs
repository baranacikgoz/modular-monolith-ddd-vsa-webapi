using BehaviorTracer.Model;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BehaviorTracer.Analysis;

/// <summary>
///     Code of the platform holds no business of its own. What it does to the module's data is listed all the same: the
///     set-based statements it runs on the rows its type parameters stand for, and what the methods of the walked class
///     that it calls back into do.
/// </summary>
internal sealed class PlatformWalk(ProgramIndex index, MethodResolver resolver, Subjects subjects, StateWrites writes, EffectLog log)
{
    public static bool IsPlatform(MethodBody body) => body.Project.StartsWith(Conventions.PlatformProjectPrefix, StringComparison.Ordinal);

    public IEnumerable<TraceStep> Through(TraceScope platform, HashSet<string> seen)
    {
        var model = platform.Body.Model;
        foreach (var call in platform.Body.Node.DescendantNodes().OfType<InvocationExpressionSyntax>())
        {
            if (MethodResolver.TargetOf(call, model) is not { } target)
            {
                continue;
            }

            writes.SetBased(platform, call, target.ReducedFrom ?? target);
            foreach (var step in CalledBy(platform, call, target, seen))
            {
                yield return step;
            }
        }
    }

    private IEnumerable<TraceStep> CalledBy(TraceScope platform, InvocationExpressionSyntax call, IMethodSymbol target, HashSet<string> seen)
    {
        var receiver = MethodResolver.ReceiverOf(call.Expression);
        var onItself = !target.IsStatic && receiver is null or ThisExpressionSyntax;
        var thisType = onItself ? platform.Frame.ThisType : null;
        var key = onItself
            ? resolver.Resolve(target, receiver, thisType)
            : ProgramIndex.Key(target.ReducedFrom ?? target);
        if (key is null || !index.TryGetBody(key, out var body) || !seen.Add(key) || !log.TryOpen(platform, call, out var when, out _))
        {
            yield break;
        }

        var subject = new Subject(null, false, Types: Subjects.TypesAt(platform, receiver, target));
        if (IsPlatform(body))
        {
            var next = new TraceScope(
                platform.Run, key, body, new Frame(thisType, subject), [.. platform.Via, TraceScope.ShortName(key)], when);
            foreach (var step in Through(next, seen))
            {
                yield return step;
            }
        }
        else if (onItself)
        {
            var unknown = new Value[body.Parameters.Count];
            Array.Fill(unknown, Value.Unknown);
            yield return new TraceStep(
                key, unknown, thisType, subject with { Types = subjects.Merged(subject.Types, thisType) }, platform.Via, when);
        }
    }
}
