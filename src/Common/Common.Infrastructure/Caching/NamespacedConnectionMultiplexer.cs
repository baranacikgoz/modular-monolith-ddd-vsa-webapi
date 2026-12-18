using System.Reflection;
using StackExchange.Redis;
using StackExchange.Redis.KeyspaceIsolation;

namespace Common.Infrastructure.Caching;

/// <summary>
///     A connection whose databases read and write under the application's name, so several applications can share
///     one Redis server and no caller has to remember it. Channels are named apart by the connection itself
///     (<see cref="ConfigurationOptions.ChannelPrefix" />).
/// </summary>
/// <remarks>
///     A proxy, because the client's interface holds members it no longer lets code call, which a hand-written
///     decorator could not pass on. Its runtime type derives from this class, so the class cannot be sealed.
/// </remarks>
#pragma warning disable CA1852 // Sealed types cannot be proxied.
internal class NamespacedConnectionMultiplexer : DispatchProxy
#pragma warning restore CA1852
{
    private IConnectionMultiplexer _decoree = null!;
    private string _keyPrefix = null!;

    public static IConnectionMultiplexer Over(IConnectionMultiplexer decoree, string keyPrefix)
    {
        var connection = Create<IConnectionMultiplexer, NamespacedConnectionMultiplexer>();
        var proxy = (NamespacedConnectionMultiplexer)connection;
        proxy._decoree = decoree;
        proxy._keyPrefix = keyPrefix;
        return connection;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        ArgumentNullException.ThrowIfNull(targetMethod);

        var result = targetMethod.Invoke(_decoree, BindingFlags.DoNotWrapExceptions, binder: null, args, culture: null);
        return result is IDatabase database ? database.WithKeyPrefix(_keyPrefix) : result;
    }
}
