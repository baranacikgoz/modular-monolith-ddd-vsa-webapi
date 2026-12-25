using Common.Domain.ResultMonad;

namespace Common.Infrastructure.Resiliency;

/// <summary>
///     A third party the call cannot do without could not be asked or did not answer. It stays an exception, so a consumer
///     that lets it out is retried and a permission check that meets it grants nothing. A request that ends in it is
///     answered with <see cref="Answer" />. It is an <see cref="HttpRequestException" />, so <see cref="HttpClientOutage" />
///     knows it.
/// </summary>
#pragma warning disable CA1032 // Without the error to answer with, the exception says nothing its cause does not.
public sealed class DependencyOutageException : HttpRequestException
#pragma warning restore CA1032
{
    public DependencyOutageException(Error answer, Exception cause)
        : base($"A dependency did not answer: {answer?.Key}.", cause, (cause as HttpRequestException)?.StatusCode)
    {
        ArgumentNullException.ThrowIfNull(answer);

        Answer = answer;
    }

    /// <summary>What the caller of the API is told. The module that owns the dependency names it.</summary>
    public Error Answer { get; }
}
