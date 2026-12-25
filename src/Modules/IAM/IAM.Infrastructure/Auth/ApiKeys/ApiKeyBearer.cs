using System.Diagnostics;
using System.Net;
using Common.Application.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace IAM.Infrastructure.Auth.ApiKeys;

/// <summary>
///     Lets <c>Authorization: Bearer</c> carry an API key: the key is replaced by the access token of its client before
///     JwtBearer reads the header, so nothing behind authentication knows the difference. The raw key never stays on the
///     request. A SignalR hub takes no key.
/// </summary>
internal static class ApiKeyBearer
{
    private const string BearerPrefix = "Bearer ";
    private static readonly object RefusalItem = new();

    public static async Task SubstituteAsync(MessageReceivedContext context)
    {
        var httpContext = context.HttpContext;
        var authorization = httpContext.Request.Headers.Authorization.ToString();
        if (!authorization.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var key = authorization[BearerPrefix.Length..].Trim();
        var prefix = httpContext.RequestServices.GetRequiredService<IOptions<KeycloakOptions>>().Value.ApiKeyPrefix;
        if (!key.StartsWith(prefix + "_", StringComparison.Ordinal))
        {
            return;
        }

        httpContext.Request.Headers.Remove("Authorization");

        if (httpContext.Request.Path.StartsWithSegments("/hubs", StringComparison.Ordinal))
        {
            return;
        }

        var exchanger = httpContext.RequestServices.GetRequiredService<ApiKeyTokenExchanger>();
        var exchange = await exchanger.ExchangeAsync(
            key,
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            httpContext.RequestServices,
            httpContext.RequestAborted);

        switch (exchange.Status)
        {
            case ApiKeyExchangeStatus.Exchanged:
                httpContext.Request.Headers.Authorization = BearerPrefix + exchange.AccessToken;
                context.Token = exchange.AccessToken;
                if (ApiKeyFormat.TryParse(key, prefix, out var keyId, out _))
                {
                    Activity.Current?.SetTag("apikey.id", keyId);
                }

                break;
            case ApiKeyExchangeStatus.Throttled:
                httpContext.Items[RefusalItem] = HttpStatusCode.TooManyRequests;
                break;
            case ApiKeyExchangeStatus.Unavailable:
                httpContext.Items[RefusalItem] = HttpStatusCode.ServiceUnavailable;
                break;
            case ApiKeyExchangeStatus.Faulted:
                httpContext.Items[RefusalItem] = HttpStatusCode.InternalServerError;
                break;
        }
    }

    /// <summary>Why a request without a token was refused, when an API key is the reason it is not a plain 401.</summary>
    public static HttpStatusCode ChallengeStatus(HttpContext httpContext) =>
        httpContext.Items[RefusalItem] is HttpStatusCode status ? status : HttpStatusCode.Unauthorized;
}
