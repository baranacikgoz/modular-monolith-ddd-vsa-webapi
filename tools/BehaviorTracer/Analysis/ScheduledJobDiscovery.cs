using BehaviorTracer.Model;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BehaviorTracer.Analysis;

/// <summary>
///     A recurring job starts where it is registered: <c>AddOrUpdate&lt;Job&gt;(id, job =&gt; job.Run(...), () =&gt; cron)</c>.
///     The method the lambda calls is the entry point, the job class in the lambda is the class that runs it. A
///     registration that only passes its arguments on (a wrapper around the job manager) is not a registration of its
///     own: the caller of the wrapper is. Any other registration the tracer cannot read is reported.
/// </summary>
internal static class ScheduledJobDiscovery
{
    public static void Add(
        ProgramIndex index,
        MethodBody owner,
        InvocationExpressionSyntax registration,
        Dictionary<string, int> ids,
        List<EntryPoint> entries,
        List<UnresolvedRegistration> unresolved)
    {
        var model = owner.Model;
        if (registration.Expression is not MemberAccessExpressionSyntax { Name.Identifier.Text: Conventions.RecurringRegistrationMethod }
            || registration.ArgumentList.Arguments.Count < 2
            || !IsRecurringRegistration(model, registration))
        {
            return;
        }

        var arguments = registration.ArgumentList.Arguments;
        var jobId = model.GetConstantValue(arguments[0].Expression).Value as string ?? ConditionText.Compact(arguments[0].Expression);
        var where = $"recurring job {jobId} in {EntryDiscovery.MethodName(EntryDiscovery.Describe(owner, registration))}";

        if (arguments[1].Expression is not LambdaExpressionSyntax lambda)
        {
            if (model.GetSymbolInfo(arguments[1].Expression).Symbol is not IParameterSymbol)
            {
                unresolved.Add(new UnresolvedRegistration(where, "the job is not a lambda; register a lambda that calls the job method so it can be read"));
            }

            return;
        }

        if (lambda.Body is not InvocationExpressionSyntax call || MethodResolver.TargetOf(call, model) is not { } target)
        {
            unresolved.Add(new UnresolvedRegistration(where, "the job lambda is not a single method call"));
            return;
        }

        var jobType = JobTypeOf(call, target, model);
        if (new MethodResolver(index).Resolve(target, MethodResolver.ReceiverOf(call.Expression), jobType) is not { } key || !index.TryGetBody(key, out _))
        {
            unresolved.Add(new UnresolvedRegistration(where, "the job method has no body in the analyzed projects"));
            return;
        }

        var cron = arguments.Count > 2 ? CronOf(arguments[2].Expression, model) : string.Empty;
        var id = EntryDiscovery.UniqueId($"{EntryDiscovery.MethodName(jobType)}.{target.Name}", ids);
        entries.Add(new EntryPoint(EntryKind.ScheduledJob, id, key, jobType, null, new ScheduleInfo(jobId, cron)));
    }

    private static bool IsRecurringRegistration(SemanticModel model, InvocationExpressionSyntax registration)
    {
        var info = model.GetSymbolInfo(registration);
        var method = (info.Symbol ?? info.CandidateSymbols.FirstOrDefault()) as IMethodSymbol;
        return method is not null && Conventions.RecurringRegistrationTypes.Contains((method.ReducedFrom ?? method).ContainingType.Name);
    }

    // The class named in the registration runs the job, even when the method is inherited from a base class.
    private static string JobTypeOf(InvocationExpressionSyntax call, IMethodSymbol target, SemanticModel model)
    {
        var receiver = MethodResolver.ReceiverOf(call.Expression);
        var type = receiver is null ? null : model.GetTypeInfo(receiver).Type;
        return ProgramIndex.Key(type ?? target.ContainingType);
    }

    // The schedule is the source of the cron expression (an option property), never its configured value.
    private static string CronOf(ExpressionSyntax expression, SemanticModel model)
    {
        var value = expression is LambdaExpressionSyntax { Body: ExpressionSyntax body } ? body : expression;
        if (model.GetConstantValue(value).Value is string constant)
        {
            return constant;
        }

        return value is IdentifierNameSyntax name
               && model.GetSymbolInfo(name).Symbol is ILocalSymbol local
               && local.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() is VariableDeclaratorSyntax { Initializer: { } initializer }
            ? ConditionText.Compact(initializer.Value)
            : ConditionText.Compact(value);
    }
}
