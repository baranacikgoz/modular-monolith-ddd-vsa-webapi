using System.Collections.Concurrent;
using Xunit;

namespace Common.Tests.Helpers;

/// <summary>
///     How many values the running test has asked for so far. <see cref="TestIds" /> and <see cref="TestData" /> number their
///     values by it, so the first value of a test is the same on every run and no two values of one test are the same.
/// </summary>
internal static class TestSequence
{
    private static readonly ConcurrentDictionary<string, int> _taken = new(StringComparer.Ordinal);

    /// <summary>The name that tells the running test from every other one: its display name, arguments of a theory row included.</summary>
    public static string TestName =>
        TestContext.Current.Test?.TestDisplayName
        ?? throw new InvalidOperationException(
            "A value belongs to a running test. A value of a static field or of a class that no test is running is a literal.");

    /// <summary>The position of the next value of the running test, counted from 1.</summary>
    public static int Next() => _taken.AddOrUpdate(TestName, 1, (_, taken) => taken + 1);
}
