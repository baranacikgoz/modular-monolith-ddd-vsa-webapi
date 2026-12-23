using System.Net;
using Common.Domain.ResultMonad;
using Xunit;

namespace Common.Tests;

#pragma warning disable CA1707 // Remove the underscores from member name

public sealed class ResultCombineTests
{
    private static readonly Error _first = new() { Key = "CombinedFirst", StatusCode = HttpStatusCode.BadRequest };
    private static readonly Error _second = new() { Key = "CombinedSecond", StatusCode = HttpStatusCode.Conflict };

    [Fact]
    public void Combine_WhenAllSucceed_GivesTheValuesInOrder()
    {
        var combined = new[] { Result<int>.Success(3), Result<int>.Success(1), Result<int>.Success(2) }.Combine();

        Assert.False(combined.IsFailure);
        Assert.Equal([3, 1, 2], combined.Value!);
    }

    [Fact]
    public void Combine_OfNothing_IsASuccess()
    {
        Assert.Empty(Array.Empty<Result<int>>().Combine().Value!);
        Assert.False(Array.Empty<Result>().Combine().IsFailure);
    }

    [Fact]
    public void Combine_OfALazySequence_AnswersTheFirstFailureAndRunsNothingAfterIt()
    {
        var ran = new List<int>();

        var combined = Enumerable.Range(1, 4)
            .Select(i =>
            {
                ran.Add(i);
                return i switch
                {
                    2 => Result<int>.Failure(_first),
                    3 => Result<int>.Failure(_second),
                    _ => Result<int>.Success(i)
                };
            })
            .Combine();

        Assert.Same(_first, combined.Error);
        Assert.Equal([1, 2], ran);
    }

    [Fact]
    public void Combine_OfResultsWithoutAValue_AnswersTheFirstFailureAndRunsNothingAfterIt()
    {
        var ran = new List<int>();

        var combined = Enumerable.Range(1, 3)
            .Select(i =>
            {
                ran.Add(i);
                return i == 2 ? Result.Failure(_first) : Result.Success;
            })
            .Combine();

        Assert.Same(_first, combined.Error);
        Assert.Equal([1, 2], ran);
    }

    [Fact]
    public async Task CombineAsync_WhenAllSucceed_GivesTheValuesInOrder()
    {
        var combined = await Enumerable.Range(1, 3).CombineAsync(i => Task.FromResult(Result<string>.Success($"v{i}")));

        Assert.Equal(["v1", "v2", "v3"], combined.Value!);
    }

    [Fact]
    public async Task CombineAsync_AnswersTheFirstFailureAndRunsNothingAfterIt()
    {
        var ran = new List<int>();

        var combined = await Enumerable.Range(1, 3).CombineAsync(async i =>
        {
            ran.Add(i);
            await Task.Yield();
            return i == 2 ? Result<int>.Failure(_first) : Result<int>.Success(i);
        });

        Assert.Same(_first, combined.Error);
        Assert.Equal([1, 2], ran);
    }
}

#pragma warning restore CA1707
