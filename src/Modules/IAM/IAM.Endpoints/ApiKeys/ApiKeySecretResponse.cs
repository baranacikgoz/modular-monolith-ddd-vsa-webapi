namespace IAM.Endpoints.ApiKeys;

public sealed record ApiKeySecretResponse
{
    public required string Id { get; init; }

    /// <summary>The whole key, sent as <c>Authorization: Bearer</c>. It is shown only in this response.</summary>
    public required string Key { get; init; }
}
