using System.Collections.Concurrent;
using Common.Domain.ResultMonad;
using IAM.Application.Captcha.Services;
using IAM.Application.Keycloak;
using IAM.Domain.Captcha;
using Notifications.Application.Email;
using Notifications.Application.Sms;

namespace IAM.Tests;

/// <summary>Answers for a captcha service that is down when it is sent <see cref="ServiceDownToken" />.</summary>
internal sealed class FaultInjectingCaptchaService(ICaptchaService inner) : ICaptchaService
{
    public const string ServiceDownToken = "captcha-service-down";

    public string GetClientKey()
    {
        return inner.GetClientKey();
    }

    public Task<Result> ValidateAsync(string captchaToken, CancellationToken cancellationToken)
    {
        return captchaToken == ServiceDownToken
            ? Task.FromResult<Result>(CaptchaErrors.CaptchaServiceUnavailable)
            : inner.ValidateAsync(captchaToken, cancellationToken);
    }
}

/// <summary>A send to a marked phone number is refused with the error the test chose.</summary>
internal sealed class FaultInjectingSmsGateway(ISmsGateway inner) : ISmsGateway
{
    private static readonly ConcurrentDictionary<string, Error> Refusals = new();

    public static void RefuseSendsTo(string phoneNumber, Error error)
    {
        Refusals[phoneNumber] = error;
    }

    public Task<Result> SendAsync(SmsMessage message, CancellationToken cancellationToken)
    {
        return Refusals.TryGetValue(message.PhoneNumber, out var error)
            ? Task.FromResult<Result>(error)
            : inner.SendAsync(message, cancellationToken);
    }
}

/// <summary>A send to a marked address is refused with the error the test chose.</summary>
internal sealed class FaultInjectingEmailGateway(IEmailGateway inner) : IEmailGateway
{
    private static readonly ConcurrentDictionary<string, Error> Refusals = new();

    public static void RefuseSendsTo(string email, Error error)
    {
        Refusals[email] = error;
    }

    public Task<Result> SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        return Refusals.TryGetValue(message.To, out var error)
            ? Task.FromResult<Result>(error)
            : inner.SendAsync(message, cancellationToken);
    }
}

/// <summary>
///     The token endpoint failing or being raced, once, for one username or refresh token. Every mark is taken off by
///     the call that meets it, so it never reaches another test's sign-in.
/// </summary>
internal sealed class FaultInjectingKeycloakTokenClient(IKeycloakTokenClient inner) : IKeycloakTokenClient
{
    private static readonly ConcurrentDictionary<string, Error> Refusals = new();
    private static readonly ConcurrentDictionary<string, Func<IKeycloakTokenClient, Task>> BeforeTrustedLogin = new();
    private static readonly ConcurrentDictionary<string, Exception> RevocationFailures = new();

    public static void RefuseNext(string usernameOrRefreshToken, Error error)
    {
        Refusals[usernameOrRefreshToken] = error;
    }

    /// <summary>
    ///     Runs <paramref name="concurrent" /> between a request's decision to sign <paramref name="username" /> in and
    ///     the sign-in itself, with the real token client: what another request of the same user does meanwhile.
    /// </summary>
    public static void RunBeforeNextTrustedLogin(string username, Func<IKeycloakTokenClient, Task> concurrent)
    {
        BeforeTrustedLogin[username] = concurrent;
    }

    /// <summary>The session that the next password login of <paramref name="username" /> opens cannot be revoked, once.</summary>
    public static void FailRevocationOfNextSessionOf(string username, Exception failure)
    {
        RevocationFailures[username] = failure;
    }

    public async Task<Result<KeycloakTokens>> TrustedLoginAsync(string username, CancellationToken cancellationToken)
    {
        if (Refusals.TryRemove(username, out var error))
        {
            return error;
        }

        if (BeforeTrustedLogin.TryRemove(username, out var concurrent))
        {
            await concurrent(inner);
        }

        return await inner.TrustedLoginAsync(username, cancellationToken);
    }

    public async Task<Result<KeycloakTokens>> PasswordLoginAsync(string username, string password, CancellationToken cancellationToken)
    {
        if (Refusals.TryRemove(username, out var error))
        {
            return error;
        }

        var result = await inner.PasswordLoginAsync(username, password, cancellationToken);
        if (result.Value is { } tokens && RevocationFailures.TryRemove(username, out var failure))
        {
            FaultInjectingKeycloakAdminClient.FailNextRevocationOf(tokens.SessionId, failure);
        }

        return result;
    }

    public Task<Result<KeycloakTokens>> RefreshAsync(string refreshToken, CancellationToken cancellationToken)
    {
        return Refusals.TryRemove(refreshToken, out var error)
            ? Task.FromResult<Result<KeycloakTokens>>(error)
            : inner.RefreshAsync(refreshToken, cancellationToken);
    }

    public Task<Result<string>> ClientCredentialsAsync(string clientId, string clientSecret, CancellationToken cancellationToken)
    {
        return inner.ClientCredentialsAsync(clientId, clientSecret, cancellationToken);
    }
}
