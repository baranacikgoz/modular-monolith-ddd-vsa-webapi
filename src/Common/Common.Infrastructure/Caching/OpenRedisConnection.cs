using StackExchange.Redis;

namespace Common.Infrastructure.Caching;

/// <summary>
///     Opens a new connection to the cache's Redis, for a consumer that owns it and closes it. A library handed the
///     shared <see cref="IConnectionMultiplexer" /> instead closes it under everyone else while the host shuts down.
/// </summary>
public delegate Task<IConnectionMultiplexer> OpenRedisConnection(TextWriter? log);
