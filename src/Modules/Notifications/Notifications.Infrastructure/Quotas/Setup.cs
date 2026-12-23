using Common.Application.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Notifications.Application.Quotas;

namespace Notifications.Infrastructure.Quotas;

internal static class Setup
{
    public static IServiceCollection AddSendQuotas(this IServiceCollection services, IConfiguration configuration)
    {
        var useRedis = configuration.GetSection(nameof(CachingOptions)).GetValue<bool>(nameof(CachingOptions.UseRedis));

        services.AddSingleton<InProcessSendQuota>();
        return useRedis
            ? services.AddSingleton<ISendQuota, RedisSendQuota>()
            : services.AddSingleton<ISendQuota>(sp => sp.GetRequiredService<InProcessSendQuota>());
    }
}
