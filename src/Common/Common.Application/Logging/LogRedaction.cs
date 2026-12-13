using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Common.Application.Logging;

/// <summary>The parts of a request the request log must not hold: credentials and personal data.</summary>
[Flags]
public enum LogRedaction
{
    None = 0,
    RequestBody = 1,
    ResponseBody = 2,
    QueryString = 4
}

/// <summary>
///     Endpoint metadata the request logging middleware reads. An endpoint declares what it carries where it is
///     mapped, so a new route cannot be missing from a list kept somewhere else.
/// </summary>
public sealed record LogRedactionMetadata(LogRedaction Redaction)
{
    /// <summary>
    ///     What to withhold for a request to <paramref name="endpoint" />. Nothing is known about a request no route
    ///     matched, so what the client sent is withheld.
    /// </summary>
    public static LogRedaction Of(Endpoint? endpoint)
    {
        return endpoint is RouteEndpoint
            ? endpoint.Metadata.GetOrderedMetadata<LogRedactionMetadata>()
                .Aggregate(LogRedaction.None, (all, metadata) => all | metadata.Redaction)
            : LogRedaction.RequestBody | LogRedaction.QueryString;
    }
}

public static class LogRedactionExtensions
{
    public static TBuilder RedactRequestBodyInLogs<TBuilder>(this TBuilder builder)
        where TBuilder : IEndpointConventionBuilder
    {
        return builder.WithMetadata(new LogRedactionMetadata(LogRedaction.RequestBody));
    }

    public static TBuilder RedactResponseBodyInLogs<TBuilder>(this TBuilder builder)
        where TBuilder : IEndpointConventionBuilder
    {
        return builder.WithMetadata(new LogRedactionMetadata(LogRedaction.ResponseBody));
    }

    public static TBuilder RedactQueryStringInLogs<TBuilder>(this TBuilder builder)
        where TBuilder : IEndpointConventionBuilder
    {
        return builder.WithMetadata(new LogRedactionMetadata(LogRedaction.QueryString));
    }
}
