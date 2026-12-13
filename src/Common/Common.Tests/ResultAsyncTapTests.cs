using Common.Domain.ResultMonad;
using Xunit;

#pragma warning disable CA1515, CA1707

namespace Common.Tests;

// A tap step keeps the value and takes only the step's failure. A delegate shape without its own overload binds to
// Func<T, Task>, which drops that failure. The delegates below are written as plain lambdas on purpose: that is the
// shape the compiler cannot convert to Task<Result>.
public sealed class ResultAsyncTapTests
{
    private static readonly Error SomeError = new() { Key = "SomeError" };

    private static Task<Result> FailingStep() => Task.FromResult(Result.Failure(SomeError));

    private static Task<Result<string>> FailingValueStep() => Task.FromResult(Result<string>.Failure(SomeError));

    private static Task<Result<int>> Source() => Task.FromResult(Result<int>.Success(1));

    [Fact]
    public async Task TapAsync_OnAsyncSource_KeepsTheStepFailure()
    {
        var result = await Source().TapAsync(_ => FailingStep());

        Assert.Same(SomeError, result.Error);
    }

    [Fact]
    public async Task TapAsync_OnAsyncSource_KeepsTheFailureOfAStepWithAnotherValueType()
    {
        var result = await Source().TapAsync(_ => FailingValueStep());

        Assert.Same(SomeError, result.Error);
    }

    [Fact]
    public async Task TapAsync_OnSyncSource_KeepsTheFailureOfAStepWithAnotherValueType()
    {
        var result = await Result<int>.Success(1).TapAsync(_ => FailingValueStep());

        Assert.Same(SomeError, result.Error);
    }

    [Fact]
    public async Task TapWhenAsync_KeepsTheFailureOfAStepWithAnotherValueType()
    {
        var result = await Source().TapWhenAsync(_ => FailingValueStep(), () => true);

        Assert.Same(SomeError, result.Error);
    }

    [Fact]
    public async Task TapAsync_WhenTheStepSucceeds_KeepsTheSourceValue()
    {
        var result = await Source().TapAsync(_ => Task.FromResult(Result<string>.Success("ignored")));

        Assert.False(result.IsFailure);
        Assert.Equal(1, result.Value);
    }
}
