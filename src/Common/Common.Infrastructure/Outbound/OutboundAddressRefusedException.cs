using Common.Domain.Outbound;

namespace Common.Infrastructure.Outbound;

/// <summary>
///     The outbound connection was refused because the host is, or resolves to, an address its <see cref="IOutboundAddressRule" />
///     does not allow. Nothing was sent. The HTTP handler wraps what its connect callback throws in an
///     <see cref="HttpRequestException" />, so a caller recognises this cause with <see cref="IsCauseOf" />.
/// </summary>
public sealed class OutboundAddressRefusedException : InvalidOperationException
{
    public OutboundAddressRefusedException()
    {
    }

    public OutboundAddressRefusedException(string message) : base(message)
    {
    }

    public OutboundAddressRefusedException(string message, Exception innerException) : base(message, innerException)
    {
    }

    public static OutboundAddressRefusedException ForHost(string host)
    {
        return new OutboundAddressRefusedException($"The host '{host}' is, or resolves to, an address this server may not call.");
    }

    public static bool IsCauseOf(Exception exception)
    {
        for (var current = exception; current is not null; current = current.InnerException)
        {
            if (current is OutboundAddressRefusedException)
            {
                return true;
            }
        }

        return false;
    }
}
