using System.Net;
using Common.Domain.ResultMonad;

namespace Notifications.Application.Email;

public static class EmailErrors
{
    /// <summary>The gateway is unreachable or returned malformed data.</summary>
    public static readonly Error ProviderUnavailable =
        new() { Key = nameof(ProviderUnavailable), StatusCode = HttpStatusCode.BadGateway };

    /// <summary>No answer came in time. The gateway may have taken the message, so nobody may be told that it was not sent.</summary>
    public static readonly Error OutcomeUnknown =
        new() { Key = nameof(OutcomeUnknown), StatusCode = HttpStatusCode.GatewayTimeout };

    /// <summary>The gateway rejected the request (bad credentials, header, content, or account state).</summary>
    public static readonly Error Rejected =
        new() { Key = nameof(Rejected), StatusCode = HttpStatusCode.BadGateway };

    /// <summary>A send-rate cap (ours or the provider's) was hit.</summary>
    public static readonly Error Throttled =
        new() { Key = nameof(Throttled), StatusCode = HttpStatusCode.ServiceUnavailable };
}
