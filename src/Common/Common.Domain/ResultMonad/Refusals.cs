using System.Diagnostics;

namespace Common.Domain.ResultMonad;

/// <summary>
///     Announces every failed result as it is made, to whoever listens to <see cref="Source" />. A refusal that is handled
///     and never answered, as in a consumer or a job, shows nowhere else. Nobody listening costs one check.
/// </summary>
public static class Refusals
{
    public const string Source = "Common.Domain.Refusals";
    public const string Made = "Refused";

    private static readonly DiagnosticListener _listener = new(Source);

    internal static void Note(Error? error)
    {
        if (error is not null && _listener.IsEnabled(Made))
        {
            _listener.Write(Made, error);
        }
    }
}
