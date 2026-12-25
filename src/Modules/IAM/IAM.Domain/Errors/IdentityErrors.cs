using System.Net;
using Common.Domain.ResultMonad;

namespace IAM.Domain.Errors;

public static class IdentityErrors
{
    public static readonly Error PhoneNumberAlreadyRegistered = new()
    {
        Key = nameof(PhoneNumberAlreadyRegistered),
        StatusCode = HttpStatusCode.Conflict
    };

    public static readonly Error EmailAlreadyRegistered = new()
    {
        Key = nameof(EmailAlreadyRegistered),
        StatusCode = HttpStatusCode.Conflict
    };

    /// <summary>Wrong email/password, unknown user, disabled or temporarily locked account. One message for all: never leak which.</summary>
    public static readonly Error InvalidCredentials = new()
    {
        Key = nameof(InvalidCredentials),
        StatusCode = HttpStatusCode.Unauthorized
    };

    /// <summary>Keycloak rejected the user representation (user profile validation).</summary>
    public static readonly Error IdentityProviderRejectedUser = new()
    {
        Key = nameof(IdentityProviderRejectedUser),
        StatusCode = HttpStatusCode.BadRequest
    };

    /// <summary>
    ///     Same rejection, carrying the offending field and Keycloak's message key (e.g. <c>error-invalid-length</c>)
    ///     so the caller knows what to fix. Falls back to the generic error when Keycloak sent no detail.
    /// </summary>
    public static Error IdentityProviderRejectedUserField(string? field, string? message)
    {
        if (string.IsNullOrEmpty(field) && string.IsNullOrEmpty(message))
        {
            return IdentityProviderRejectedUser;
        }

        return new Error
        {
            Key = nameof(IdentityProviderRejectedUser),
            StatusCode = HttpStatusCode.BadRequest,
            ParameterName = field,
            SubErrors = [string.IsNullOrEmpty(field) ? message! : $"{field}: {message}"]
        };
    }

    /// <summary>Keycloak is unreachable, timed out, the circuit is open, it had no room for the call, or its answer cannot be read.</summary>
    public static readonly Error IdentityProviderUnavailable = new()
    {
        Key = nameof(IdentityProviderUnavailable),
        StatusCode = HttpStatusCode.BadGateway
    };
}
