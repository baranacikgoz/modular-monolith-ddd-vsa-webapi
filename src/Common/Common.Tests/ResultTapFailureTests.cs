using Common.Domain.ResultMonad;
using Xunit;

#pragma warning disable CA1515, CA1707

namespace Common.Tests;

public sealed class ResultTapFailureTests
{
    private static readonly Error SomeError = new() { Key = "SomeError" };

    private readonly List<Error> _seen = [];

    private Task SeeAsync(Error error)
    {
        _seen.Add(error);
        return Task.CompletedTask;
    }

    [Fact]
    public void TapFailure_WhenItFailed_RunsTheStepAndKeepsTheFailure()
    {
        var plain = Result.Failure(SomeError).TapFailure(_seen.Add);
        var withValue = Result<int>.Failure(SomeError).TapFailure(_seen.Add);

        Assert.Same(SomeError, plain.Error);
        Assert.Same(SomeError, withValue.Error);
        Assert.Equal([SomeError, SomeError], _seen);
    }

    [Fact]
    public void TapFailure_WhenItSucceeded_LeavesTheStepOutAndKeepsTheValue()
    {
        var plain = Result.Success.TapFailure(_seen.Add);
        var withValue = Result<int>.Success(1).TapFailure(_seen.Add);

        Assert.False(plain.IsFailure);
        Assert.Equal(1, withValue.Value);
        Assert.Empty(_seen);
    }

    [Fact]
    public async Task TapFailureAsync_WhenItFailed_WaitsForTheStepAndKeepsTheFailure()
    {
        var plain = await Result.Failure(SomeError).TapFailureAsync(SeeAsync);
        var awaited = await Task.FromResult(Result.Failure(SomeError)).TapFailureAsync(SeeAsync);

        Assert.Same(SomeError, plain.Error);
        Assert.Same(SomeError, awaited.Error);
        Assert.Equal([SomeError, SomeError], _seen);
    }

    [Fact]
    public async Task TapFailureAsync_WhenItSucceeded_LeavesTheStepOut()
    {
        var plain = await Result.Success.TapFailureAsync(SeeAsync);
        var awaited = await Task.FromResult(Result.Success).TapFailureAsync(SeeAsync);

        Assert.False(plain.IsFailure);
        Assert.False(awaited.IsFailure);
        Assert.Empty(_seen);
    }
}
