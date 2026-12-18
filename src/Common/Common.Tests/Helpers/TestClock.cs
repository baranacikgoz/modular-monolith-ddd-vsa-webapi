using Microsoft.Extensions.DependencyInjection;

namespace Common.Tests.Helpers;

/// <summary>
///     The clock of the tests of the modules, which never name the system clock (the architecture test of the module tests
///     forbids it). A test of a service built by hand that touches no database and no host gives it a <see cref="TestClock" />
///     and takes its times from <see cref="Start" />. Any other test takes the time of the host, <see cref="HostNow" />, because
///     the host and its database compare times with each other and a time that is not the host's is early or late for them.
/// </summary>
public sealed class TestClock : TimeProvider
{
    /// <summary>The instant a <see cref="TestClock" /> stands at.</summary>
    public static readonly DateTimeOffset Start = new(2026, 6, 15, 12, 0, 0, TimeSpan.Zero);

    public override DateTimeOffset GetUtcNow() => Start;

    /// <summary>The time of the host the services come from.</summary>
    public static DateTimeOffset HostNow(IServiceProvider services) =>
        services.GetRequiredService<TimeProvider>().GetUtcNow();
}
