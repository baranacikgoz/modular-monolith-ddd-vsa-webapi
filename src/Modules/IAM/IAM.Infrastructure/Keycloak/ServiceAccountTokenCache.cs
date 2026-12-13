namespace IAM.Infrastructure.Keycloak;

/// <summary>
///     Per-instance holder for the service-account token. Singleton so every transient
///     <see cref="ServiceAccountTokenProvider" /> (typed HttpClient) in this process shares one token and one
///     refresh lock. Deliberately not shared across instances: client-credentials grants are independent, each
///     instance renews its own token once per lifetime (minutes), and a shared cache would only place a bearer
///     secret in Redis for no benefit.
///     <para>
///         Deliberately not disposable: a refresh can still be running or queued when the container is disposed at
///         shutdown, and disposing the lock then leaves every queued caller blocked forever.
///     </para>
/// </summary>
#pragma warning disable CA1001 // Deliberately not disposable, see the summary.
internal sealed class ServiceAccountTokenCache
#pragma warning restore CA1001
{
    private readonly SemaphoreSlim _refreshLock = new(1, 1);

    public string? AccessToken { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; } = DateTimeOffset.MinValue;

    public bool IsValid(DateTimeOffset now, TimeSpan skew)
    {
        return AccessToken is not null && ExpiresAt - skew > now;
    }

    public void Set(string accessToken, DateTimeOffset expiresAt)
    {
        AccessToken = accessToken;
        ExpiresAt = expiresAt;
    }

    public void Invalidate()
    {
        AccessToken = null;
        ExpiresAt = DateTimeOffset.MinValue;
    }

    public Task WaitAsync(CancellationToken cancellationToken)
    {
        return _refreshLock.WaitAsync(cancellationToken);
    }

    public void Release()
    {
        _refreshLock.Release();
    }
}
