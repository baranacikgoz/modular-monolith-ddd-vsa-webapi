using System.Net;
using System.Text.Json;
using Common.Infrastructure.Resiliency;

namespace IAM.Infrastructure.Keycloak;

/// <summary>What an exception of a call to Keycloak means. Every place that has to tell an outage from a refusal asks here.</summary>
internal static class KeycloakFailure
{
    /// <summary>
    ///     Keycloak could not be asked, did not answer, had no room for the call (408, 429, 5xx) or answered with something
    ///     that cannot be read. Any other 4xx is a refusal: Keycloak is up, and the request, the realm or a setting is wrong.
    /// </summary>
    public static bool IsOutage(Exception exception, CancellationToken cancellationToken)
    {
        return exception switch
        {
            JsonException => true,
            HttpRequestException { StatusCode: HttpStatusCode.RequestTimeout or HttpStatusCode.TooManyRequests } => true,
            HttpRequestException { StatusCode: < HttpStatusCode.InternalServerError } => false,
            _ => HttpClientOutage.IsCauseOf(exception, cancellationToken)
        };
    }

    /// <summary>An outage or a refusal, for a side step that logs its failure and never ends the request it belongs to.</summary>
    public static bool IsFailedCall(Exception exception, CancellationToken cancellationToken)
    {
        return exception is HttpRequestException || IsOutage(exception, cancellationToken);
    }
}
