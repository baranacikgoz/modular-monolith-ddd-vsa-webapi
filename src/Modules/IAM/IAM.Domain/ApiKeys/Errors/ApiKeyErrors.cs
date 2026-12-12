using System.Net;
using Common.Domain.ResultMonad;

namespace IAM.Domain.ApiKeys.Errors;

public static class ApiKeyErrors
{
    /// <summary>The scope may not be put on a key, or the caller does not hold it.</summary>
    public static readonly Error ApiKeyScopeNotGrantable = new()
    {
        Key = nameof(ApiKeyScopeNotGrantable),
        StatusCode = HttpStatusCode.Forbidden
    };
}
