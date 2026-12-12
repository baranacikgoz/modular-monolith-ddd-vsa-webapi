using System.Collections.Concurrent;

namespace IAM.Infrastructure.Auth.ApiKeys;

/// <summary>The access tokens this instance exchanged API keys for. A change to a key drops its entry.</summary>
public sealed class ApiKeyTokenCache
{
    private readonly ConcurrentDictionary<string, CachedApiKeyToken> _tokens = new(StringComparer.Ordinal);

    internal bool TryGet(string keyId, out CachedApiKeyToken token) => _tokens.TryGetValue(keyId, out token!);

    internal void Set(string keyId, CachedApiKeyToken token) => _tokens[keyId] = token;

    public void Forget(string keyId) => _tokens.TryRemove(keyId, out _);
}

internal sealed record CachedApiKeyToken(byte[] KeyHash, string AccessToken, DateTimeOffset Until);
