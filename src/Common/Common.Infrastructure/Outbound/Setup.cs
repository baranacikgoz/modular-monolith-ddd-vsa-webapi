using Common.Application.Options;
using Common.Domain.Outbound;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Common.Infrastructure.Outbound;

public static class Setup
{
    /// <summary>
    ///     Makes this client safe to call an address a caller typed in: every connection goes through an
    ///     <see cref="OutboundConnectGuard" /> with the given rule, no redirect is followed and no proxy is used. It replaces
    ///     the client's primary handler, so it comes after the registration of the client.
    /// </summary>
    public static IHttpClientBuilder GuardOutboundAddresses(
        this IHttpClientBuilder builder, Func<IServiceProvider, IOutboundAddressRule> ruleOf)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(ruleOf);

        builder.Services.TryAddSingleton<IHostAddressResolver, SystemHostAddressResolver>();

        return builder.ConfigurePrimaryHttpMessageHandler(serviceProvider =>
            new OutboundConnectGuard(serviceProvider.GetRequiredService<IHostAddressResolver>(), ruleOf(serviceProvider))
                .CreateHandler(TimeSpan.FromMinutes(
                    serviceProvider.GetRequiredService<IOptions<ResiliencyOptions>>().Value.PooledConnectionLifetimeMinutes)));
    }
}
