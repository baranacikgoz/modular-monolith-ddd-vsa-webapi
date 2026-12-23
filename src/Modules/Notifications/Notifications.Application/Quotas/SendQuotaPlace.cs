namespace Notifications.Application.Quotas;

/// <summary>
///     One place of an <see cref="ISendQuota" />. It goes back by itself when its owner leaves without having called
///     <see cref="Keep" />, so whatever ends an attempt before the message is handed over costs nothing.
///     <paramref name="giveBack" /> knows the counter the place came from, and takes no cancellation: a caller that left
///     must not keep the place.
/// </summary>
public sealed class SendQuotaPlace(Func<Task> giveBack) : IAsyncDisposable
{
    private bool _isKept;
    private bool _isGivenBack;

    /// <summary>
    ///     Called right before the message is handed over. From there on it may be out whatever happens, a cancelled call
    ///     included, so only a definite refusal gives the place back, with <see cref="GiveBackAsync" />.
    /// </summary>
    public void Keep() => _isKept = true;

    public async Task GiveBackAsync()
    {
        if (!_isGivenBack)
        {
            _isGivenBack = true;
            await giveBack();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (!_isKept)
        {
            await GiveBackAsync();
        }
    }
}
