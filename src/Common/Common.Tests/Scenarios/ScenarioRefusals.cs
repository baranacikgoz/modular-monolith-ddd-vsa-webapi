using System.Diagnostics;
using Common.Domain.ResultMonad;

namespace Common.Tests.Scenarios;

/// <summary>
///     Hands every failed result made on the way of an act to the log of the host whose act it is. The log follows the
///     execution context, so a host is not told what another host's test refused.
/// </summary>
internal static class ScenarioRefusals
{
    private static readonly AsyncLocal<ScenarioLog?> _log = new();

    static ScenarioRefusals()
    {
        DiagnosticListener.AllListeners.Subscribe(new Sources());
    }

    /// <summary>Gives <paramref name="log" /> the refusals made from here on, until the returned scope ends.</summary>
    public static IDisposable Follow(ScenarioLog log)
    {
        var before = _log.Value;
        _log.Value = log;
        return new Followed(before);
    }

    private sealed class Followed(ScenarioLog? before) : IDisposable
    {
        public void Dispose()
        {
            _log.Value = before;
        }
    }

    private sealed class Sources : IObserver<DiagnosticListener>
    {
        public void OnNext(DiagnosticListener value)
        {
            if (value.Name == Refusals.Source)
            {
                value.Subscribe(new Refused());
            }
        }

        public void OnCompleted()
        {
            // The listeners of a process are never complete.
        }

        public void OnError(Exception error)
        {
            // Listeners report no error.
        }
    }

    private sealed class Refused : IObserver<KeyValuePair<string, object?>>
    {
        public void OnNext(KeyValuePair<string, object?> value)
        {
            if (value.Value is Error error)
            {
                _log.Value?.NoteRefusal(error.Key);
            }
        }

        public void OnCompleted()
        {
            // The listener of refusals lives as long as the process.
        }

        public void OnError(Exception error)
        {
            // Refusals are only announced.
        }
    }
}
