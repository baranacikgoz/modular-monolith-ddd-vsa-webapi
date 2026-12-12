using Common.Application.Auth;
using Common.Application.Extensions;
using Common.Domain.ResultMonad;
using IAM.Application.Persistence;
using IAM.Domain.ApiKeys;
using IAM.Domain.ApiKeys.Errors;
using IAM.Infrastructure.Auth.ApiKey;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace IAM.Endpoints.ApiKeys.v1.Create;

internal static class Endpoint
{
    internal static void MapEndpoint(RouteGroupBuilder apiKeysApiGroup)
    {
        apiKeysApiGroup
            .MapPost("", CreateApiKeyAsync)
            .WithDescription("Create an API key with some of the caller's own scopes. The raw key is returned once.")
            .RequireScope(KeycloakScopes.ApiKeys.Create)
            .Produces<Response>()
            .TransformResultTo<Response>();
    }

    private static async Task<Result<Response>> CreateApiKeyAsync(
        Request request,
        IIamDbContext dbContext,
        ApiKeyGrants grants,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var grantable = await grants.ListForCallerAsync(httpContext, cancellationToken);
        var secret = ApiKeySecret.Generate();

        Result<ApiKey> created = request.Scopes.All(scope => grantable.Contains(scope, StringComparer.Ordinal))
            ? ApiKey.Create(request.Name, secret.Hash, secret.Hint, request.Scopes, request.ExpiresAt?.ToUniversalTime())
            : ApiKeyErrors.ApiKeyScopeNotGrantable;

        return await created
            .Tap(apiKey => dbContext.ApiKeys.Add(apiKey))
            .TapAsync(async _ => await dbContext.SaveChangesAsync(cancellationToken))
            .MapAsync(apiKey => new Response { Id = apiKey.Id, Key = secret.Value });
    }
}
