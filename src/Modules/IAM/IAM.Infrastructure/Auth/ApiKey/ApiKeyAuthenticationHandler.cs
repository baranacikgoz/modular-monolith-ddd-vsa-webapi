using System.Diagnostics;
using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Common.Application.Auth;
using Common.Application.Extensions;
using Common.Application.Localization.Resources;
using IAM.Application.Persistence;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace IAM.Infrastructure.Auth.ApiKey;

/// <summary>
///     Authenticates a machine caller by the <c>X-Api-Key</c> header. The principal it issues has the key's id as its
///     subject, its name and the scopes of the key that are still grantable, and no token:
///     <see cref="ApiKeyPermissionAuthorizationHandler" /> decides it locally, Keycloak never sees it. The key is
///     read on every request, so a revocation holds at once on every instance.
/// </summary>
internal sealed partial class ApiKeyAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> schemeOptions,
    ILoggerFactory loggerFactory,
    UrlEncoder encoder,
    IIamDbContext dbContext,
    IEnumerable<ApiKeyGrantableScopes> grantableScopes,
    TimeProvider timeProvider
) : AuthenticationHandler<AuthenticationSchemeOptions>(schemeOptions, loggerFactory, encoder)
{
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(ApiKeyDefaults.HeaderName, out var provided) ||
            string.IsNullOrEmpty(provided))
        {
            return AuthenticateResult.NoResult();
        }

        var value = provided.ToString();
        if (!ApiKeySecret.HasKeyShape(value))
        {
            return Reject();
        }

        var hash = ApiKeySecret.HashOf(value);
        var now = timeProvider.GetUtcNow();

        // Looked up by its hash, not by id.
        var key = await dbContext
            .ApiKeys
            .AsNoTracking()
            .TagWith(nameof(ApiKeyAuthenticationHandler))
            .Where(k => k.KeyHash == hash && k.RevokedAt == null && (k.ExpiresAt == null || k.ExpiresAt > now))
            .Select(k => new { k.Id, k.Name, k.Scopes })
            .SingleOrDefaultAsync(Context.RequestAborted);

        if (key is null)
        {
            return Reject();
        }

        Activity.Current?.SetTag("apikey.id", key.Id.ToString());

        var grantable = grantableScopes.SelectMany(g => g.Scopes).ToHashSet(StringComparer.Ordinal);
        var claims = new List<Claim>
        {
            new(JwtClaimNames.Subject, key.Id.ToString()), new(JwtClaimNames.PreferredUsername, key.Name)
        };
        claims.AddRange(key.Scopes
            .Where(grantable.Contains)
            .Select(scope => new Claim(ApiKeyDefaults.ScopeClaimType, scope)));

        var identity = new ClaimsIdentity(
            claims, ApiKeyDefaults.Scheme, JwtClaimNames.PreferredUsername, JwtClaimNames.Roles);

        return AuthenticateResult.Success(
            new AuthenticationTicket(new ClaimsPrincipal(identity), ApiKeyDefaults.Scheme));
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        return WriteProblemAsync(HttpStatusCode.Unauthorized);
    }

    protected override Task HandleForbiddenAsync(AuthenticationProperties properties)
    {
        return WriteProblemAsync(HttpStatusCode.Forbidden);
    }

    private AuthenticateResult Reject()
    {
        LogRejected(Logger);
        return AuthenticateResult.Fail("Invalid API key.");
    }

    private async Task WriteProblemAsync(HttpStatusCode statusCode)
    {
        if (Response.HasStarted)
        {
            return;
        }

        var localizer = Context.RequestServices.GetRequiredService<IResxLocalizer>();
        var problemDetailsService = Context.RequestServices.GetRequiredService<IProblemDetailsService>();

        var problemDetails = new ProblemDetails
        {
            Status = (int)statusCode,
            Title = statusCode == HttpStatusCode.Forbidden ? localizer.Forbidden : localizer.Unauthorized
        };
        problemDetails.AddErrorKey(statusCode.ToString());

        Response.StatusCode = (int)statusCode;
        await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = Context, ProblemDetails = problemDetails
        });
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Rejected request with an unknown, revoked or expired API key.")]
    private static partial void LogRejected(ILogger logger);
}
