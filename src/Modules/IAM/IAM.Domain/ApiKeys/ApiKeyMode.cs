namespace IAM.Domain.ApiKeys;

/// <summary>Who an API key is when it calls. A scope belongs to exactly one mode, so a key holds scopes of one mode only.</summary>
public enum ApiKeyMode
{
    /// <summary>The key is a caller of its own: it owns nothing, so it holds scopes that reach data by right.</summary>
    Platform,

    /// <summary>The key acts for one user: its scopes reach what that user owns.</summary>
    User
}
