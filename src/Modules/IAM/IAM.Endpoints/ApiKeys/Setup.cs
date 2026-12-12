using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace IAM.Endpoints.ApiKeys;

public static class Setup
{
    public static void MapApiKeysEndpoints(this RouteGroupBuilder versionedApiGroup)
    {
        var apiKeysApiGroup = versionedApiGroup
            .MapGroup("/api-keys")
            .WithTags("ApiKeys")
            .MapToApiVersion(1);

        v1.List.Endpoint.MapEndpoint(apiKeysApiGroup);
        v1.ListGrantableScopes.Endpoint.MapEndpoint(apiKeysApiGroup);
        v1.Create.Endpoint.MapEndpoint(apiKeysApiGroup);
        v1.Revoke.Endpoint.MapEndpoint(apiKeysApiGroup);
    }
}
