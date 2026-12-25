using AspNetResult = Microsoft.AspNetCore.Http.IResult;
using Common.Application.Extensions;
using Common.Application.Localization.Resources;
using Common.Application.Logging;
using Common.Domain.ResultMonad;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;

namespace Common.Application.EndpointFilters;

// In my opinion, success cases significantly outnumber failure cases.
// In this filters, no service needed for succes paths.
// So we don't have to eagerly load failure case's services. (on ctor as usual)
// That's why we're using the service provider to get the error translator and localizer if and only if failure case occur.
internal sealed class ResultToResponseTransformer(IServiceProvider serviceProvider, IWebHostEnvironment env)
    : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var resultObj = await next(context);

        // An inner filter or the framework itself (e.g. a disabled RequireFeature check,
        // minimal-API parameter binding) can short-circuit before a Result is produced,
        // yielding an ASP.NET IResult. Our Result implements only the domain IResult, so
        // it never matches here : pass the short-circuit response through untouched.
        if (resultObj is AspNetResult shortCircuit)
        {
            return shortCircuit;
        }

        if (resultObj is not Result result)
        {
            throw new InvalidOperationException(
                $"{nameof(ResultToResponseTransformer)} can only be used with Result type.");
        }

        return result.Match(
            () => Results.NoContent(),
            error => ProblemResponse.From(error, context.HttpContext, serviceProvider, env)
        );
    }
}

internal sealed class ResultToCreatedResponseTransformer<T>(IServiceProvider serviceProvider, IWebHostEnvironment env)
    : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var resultObj = await next(context);

        // See ResultToResponseTransformer above for why this check exists.
        if (resultObj is AspNetResult shortCircuit)
        {
            return shortCircuit;
        }

        if (resultObj is not Result<T> result)
        {
            throw new InvalidOperationException(
                $"{nameof(ResultToCreatedResponseTransformer<T>)} can only be used with Result<{nameof(T)}> type.");
        }

        return result.Match(
            value => Results.Created((Uri?)null, value),
            error => ProblemResponse.From(error, context.HttpContext, serviceProvider, env)
        );
    }
}

internal sealed class ResultToResponseTransformer<T>(IServiceProvider serviceProvider, IWebHostEnvironment env)
    : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var resultObj = await next(context);

        // See ResultToResponseTransformer above for why this check exists.
        if (resultObj is AspNetResult shortCircuit)
        {
            return shortCircuit;
        }

        if (resultObj is not Result<T> result)
        {
            throw new InvalidOperationException(
                $"{nameof(ResultToResponseTransformer<T>)} can only be used with Result<{nameof(T)}> type.");
        }

        return result.Match(
            value => Results.Ok(value),
            error => ProblemResponse.From(error, context.HttpContext, serviceProvider, env)
        );
    }
}

/// <summary>The one answer to an <see cref="Error" />, whether a handler returned it or an exception carried it out.</summary>
public static class ProblemResponse
{
    public static AspNetResult From(Error error, HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        return From(error, context, context.RequestServices, context.RequestServices.GetRequiredService<IWebHostEnvironment>());
    }

    internal static AspNetResult From(Error error, HttpContext context, IServiceProvider serviceProvider, IWebHostEnvironment env)
    {
        var localizer = serviceProvider.GetRequiredService<IStringLocalizer<ResxLocalizer>>();

        var problemDetails = new ProblemDetails
        {
            Status = (int)error.StatusCode,
            Title = localizer.LocalizeFromError(error),
            Instance = $"{context.Request.Method} {context.Request.Path.Value}"
        };

        problemDetails.AddErrorKey(error.Key);
        problemDetails.AddErrors(error.ParameterName, error.SubErrors ?? Array.Empty<string>());

        if (error.Value is not null)
        {
            problemDetails.Extensions.TryAdd("detail", error.Value);
        }

        problemDetails.Extensions.TryAdd("traceId", RequestTraceId.Of(context));
        problemDetails.Extensions.TryAdd("environment", env.EnvironmentName);

        return Results.Problem(problemDetails);
    }
}

/// <summary>202 Accepted: the work was queued, the body carries the handle (job id + status) the caller polls.</summary>
internal sealed class ResultToAcceptedResponseTransformer<T>(IServiceProvider serviceProvider, IWebHostEnvironment env)
    : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var resultObj = await next(context);

        // See ResultToResponseTransformer above for why this check exists.
        if (resultObj is AspNetResult shortCircuit)
        {
            return shortCircuit;
        }

        if (resultObj is not Result<T> result)
        {
            throw new InvalidOperationException(
                $"{nameof(ResultToAcceptedResponseTransformer<T>)} can only be used with Result<{nameof(T)}> type.");
        }

        return result.Match(
            value => Results.Accepted((string?)null, value),
            error => ProblemResponse.From(error, context.HttpContext, serviceProvider, env)
        );
    }
}
