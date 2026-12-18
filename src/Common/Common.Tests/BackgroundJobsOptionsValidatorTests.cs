using Common.Application.Options;
using Xunit;

#pragma warning disable CA1707 // Remove the underscores from member name

namespace Common.Tests;

public sealed class BackgroundJobsOptionsValidatorTests
{
    private static BackgroundJobsOptions Options(int workerCount, int maxPoolSize)
    {
        return new BackgroundJobsOptions
        {
            IsServer = true,
            PollingFrequencyInSeconds = 15,
            DashboardPath = "/hangfire",
            MaxPoolSize = maxPoolSize,
            WorkerCount = workerCount
        };
    }

    [Theory]
    [InlineData(8, 10)]
    [InlineData(10, 10)]
    public void Validate_WorkerCountWithinTheConnectionPoolCeiling_IsValid(int workerCount, int maxPoolSize)
    {
        var result = new BackgroundJobsOptionsValidator().Validate(Options(workerCount, maxPoolSize));

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_WorkerCountAboveTheConnectionPoolCeiling_IsInvalid()
    {
        var result = new BackgroundJobsOptionsValidator().Validate(Options(workerCount: 11, maxPoolSize: 10));

        var error = Assert.Single(result.Errors);
        Assert.Equal(nameof(BackgroundJobsOptions.WorkerCount), error.PropertyName);
    }
}
