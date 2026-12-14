using Common.Application.Options;
using Common.Infrastructure.Caching;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using Notifications.Application.Hubs;
using StackExchange.Redis;

namespace Notifications.Infrastructure.Hubs;

internal static class Setup
{
    internal static IServiceCollection AddNotificationsSignalR(this IServiceCollection services, IConfiguration configuration)
    {
        var options = configuration.GetSection(nameof(SignalROptions)).Get<SignalROptions>();

        var builder = services.AddSignalR();
        services.AddSingleton<IUserIdProvider, SubjectUserIdProvider>();

        if (options?.UseRedisBackplane == true)
        {
            builder.AddStackExchangeRedis(_ => { }); // options configured below with DI access

            services.AddSingleton<IConfigureOptions<Microsoft.AspNetCore.SignalR.StackExchangeRedis.RedisOptions>>(sp =>
                new ConfigureOptions<Microsoft.AspNetCore.SignalR.StackExchangeRedis.RedisOptions>(redisOptions =>
                {
                    // SignalR closes the connection it holds, so it opens its own: to the cache's Redis when caching
                    // uses one, otherwise to the backplane's connection string.
                    var openCacheRedis = sp.GetService<OpenRedisConnection>();
                    redisOptions.ConnectionFactory = openCacheRedis is not null
                        ? writer => openCacheRedis(writer)
                        : async writer => await ConnectionMultiplexer.ConnectAsync(
                            options.RedisConnectionString, writer);
                }));
        }

        services.AddSingleton<INotificationDispatcher, SignalRNotificationDispatcher>();

        return services;
    }
}
