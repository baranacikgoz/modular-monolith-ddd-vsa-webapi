using System.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace Common.Application.Logging;

/// <summary>The identifier an error response carries, by which a report of the error is looked up.</summary>
public static class RequestTraceId
{
    /// <summary>
    ///     The W3C trace id of the request, under which its spans and log records are found. A request nothing traces has
    ///     only the identifier of its connection, which its log records carry as <c>RequestId</c>.
    /// </summary>
    public static string Of(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return Activity.Current?.TraceId.ToHexString() ?? context.TraceIdentifier;
    }
}
