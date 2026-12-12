using System.Net;
using Common.Domain.ResultMonad;

namespace IAM.Domain.Errors;

public static class ApiKeyErrors
{
    /// <summary>The scope has no key role or is of the other mode.</summary>
    public static readonly Error ApiKeyScopeNotGrantable = new()
    {
        Key = nameof(ApiKeyScopeNotGrantable),
        StatusCode = HttpStatusCode.BadRequest
    };

    public static readonly Error ApiKeyRevoked = new()
    {
        Key = nameof(ApiKeyRevoked),
        StatusCode = HttpStatusCode.Conflict
    };

    /// <summary>The user a key would act for does not exist or is disabled.</summary>
    public static readonly Error ApiKeyUserNotUsable = new()
    {
        Key = nameof(ApiKeyUserNotUsable),
        StatusCode = HttpStatusCode.BadRequest
    };
}
