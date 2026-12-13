using Common.Application.Auth;
using Common.Application.Extensions;
using Common.Application.Logging;
using Common.Domain.ResultMonad;
using Common.Domain.StronglyTypedIds;
using IAM.Application.Keycloak;
using IAM.Domain.ApiKeys;
using IAM.Domain.Errors;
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
            .WithDescription("Create an API key holding the chosen scopes. The key is returned once.")
            .RequireScope(KeycloakScopes.ApiKeys.Manage)
            .Produces<ApiKeySecretResponse>()
            .RedactResponseBodyInLogs()
            .TransformResultTo<ApiKeySecretResponse>();
    }

    private static async Task<Result<ApiKeySecretResponse>> CreateApiKeyAsync(
        Request request,
        IKeycloakApiKeyStore store,
        IKeycloakAdminClient adminClient,
        ICurrentUser currentUser,
        CancellationToken cancellationToken)
    {
        ApplicationUserId? actsFor = request.ActsForUserId is { } userId ? new ApplicationUserId(userId) : null;
        var mode = actsFor is null ? ApiKeyMode.Platform : ApiKeyMode.User;

        return await store
            .EnsureGrantableAsync(request.Scopes, mode, cancellationToken)
            .BindAsync(() => EnsureUsableAsync(actsFor, adminClient, cancellationToken))
            .BindAsync(() => store.CreateAsync(
                new NewKeycloakApiKey(request.Name, request.Scopes, actsFor, request.ExpiresAt, currentUser.Id),
                cancellationToken))
            .MapAsync((CreatedKeycloakApiKey created) => new ApiKeySecretResponse { Id = created.Id, Key = created.Key });
    }

    private static async Task<Result> EnsureUsableAsync(
        ApplicationUserId? userId, IKeycloakAdminClient adminClient, CancellationToken cancellationToken)
    {
        if (userId is not { } id)
        {
            return Result.Success;
        }

        var user = await adminClient.GetUserAsync(id, cancellationToken);
        if (user.IsFailure)
        {
            return user.Error!.Key == nameof(Error.NotFound) ? ApiKeyErrors.ApiKeyUserNotUsable : user.Error;
        }

        return user.Value!.Enabled ? Result.Success : ApiKeyErrors.ApiKeyUserNotUsable;
    }
}
