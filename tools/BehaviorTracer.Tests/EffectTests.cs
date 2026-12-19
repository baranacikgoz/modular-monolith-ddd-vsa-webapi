using BehaviorTracer.Model;
using BehaviorTracer.Tests.Support;
using Xunit;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace BehaviorTracer.Tests;

/// <summary>The kinds of effect the tracer lists, and the marks that say which calls leave the system.</summary>
public class EffectTests
{
    [Fact]
    public void Trace_PropertyWriteOnADomainType_IsAWriteWithItsConstantValue()
    {
        var source = """
            namespace Fixture.Domain
            {
                public enum Status { Open, Cancelled }

                public sealed class Item
                {
                    public Status Status { get; private set; }

                    public void Cancel() => Status = Status.Cancelled;
                }
            }

            namespace Fixture
            {
                using Fixture.Domain;

                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/cancel", Handle);

                    private static void Handle(Item item) => item.Cancel();
                }
            }
            """;

        var card = Fixture.CardOf(Fixture.Trace(source), "Endpoint.Handle");

        Assert.Equal(["Writes Item.Status = Status.Cancelled"], Fixture.Lines(card));
    }

    [Fact]
    public void Trace_ChangeOfACollectionTheDomainTypeOwns_IsAMutation()
    {
        var source = """
            namespace Fixture.Domain
            {
                public sealed class Album
                {
                    private readonly List<string> _photos = [];

                    public void Remove(string photo) => _photos.Remove(photo);
                }
            }

            namespace Fixture
            {
                using Fixture.Domain;

                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/remove", Handle);

                    private static void Handle(Album album) => album.Remove("a");
                }
            }
            """;

        var card = Fixture.CardOf(Fixture.Trace(source), "Endpoint.Handle");

        Assert.Equal(["Mutates _photos.Remove"], Fixture.Lines(card));
    }

    [Fact]
    public void Trace_RefusalFromAStaticFactoryOnAnErrorsType_IsARefusal()
    {
        var source = """
            namespace Fixture
            {
                public static class QuotaErrors
                {
                    public static Error Exceeded(int limit) => new("exceeded");
                }

                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/use", Handle);

                    private static Error? Handle(int used) => used > 3 ? QuotaErrors.Exceeded(3) : null;
                }
            }
            """;

        var card = Fixture.CardOf(Fixture.Trace(source), "Endpoint.Handle");

        Assert.Equal(["Refuses QuotaErrors.Exceeded() when used > 3"], Fixture.Lines(card));
    }

    [Fact]
    public void Trace_CallOnAMarkedInterface_IsAnEffectOfItsKind()
    {
        var source = """
            namespace Fixture
            {
                [Outbound(OutboundKind.Sends)]
                public interface ISender
                {
                    Task SendAsync(string text, CancellationToken cancellationToken);
                }

                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/send", Handle);

                    private static Task Handle(ISender sender, CancellationToken ct) => sender.SendAsync("hi", ct);
                }
            }
            """;

        var card = Fixture.CardOf(Fixture.Trace(source), "Endpoint.Handle");

        Assert.Equal(["Sends ISender.SendAsync"], Fixture.Lines(card));
    }

    [Fact]
    public void Trace_CallOnAnUnmarkedInterface_IsNotAnEffect()
    {
        var source = """
            namespace Fixture
            {
                public interface ISender
                {
                    Task SendAsync(string text, CancellationToken cancellationToken);
                }

                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/send", Handle);

                    private static Task Handle(ISender sender, CancellationToken ct) => sender.SendAsync("hi", ct);
                }
            }
            """;

        var card = Fixture.CardOf(Fixture.Trace(source), "Endpoint.Handle");

        Assert.Empty(card.Effects);
    }

    [Fact]
    public void Trace_CallOnAMethodThatStaysInTheProcess_IsNotAnEffect()
    {
        var source = """
            namespace Fixture
            {
                [Outbound(OutboundKind.Stores)]
                public interface IStore
                {
                    [StaysInProcess("Builds an address.")]
                    string UrlOf(string key);

                    Task DeleteAsync(string key, CancellationToken cancellationToken);
                }

                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/drop", Handle);

                    private static Task Handle(IStore store, CancellationToken ct) => store.DeleteAsync(store.UrlOf("a"), ct);
                }
            }
            """;

        var card = Fixture.CardOf(Fixture.Trace(source), "Endpoint.Handle");

        Assert.Equal(["Stores IStore.DeleteAsync"], Fixture.Lines(card));
    }

    [Fact]
    public void Trace_DecoratedMarkedInterface_ShowsTheSendOnceWithTheGatesCondition()
    {
        var source = """
            namespace Fixture
            {
                [Outbound(OutboundKind.Sends)]
                public interface ISender
                {
                    Task SendAsync(string text, CancellationToken cancellationToken);
                }

                public interface IGate
                {
                    bool Allows();
                }

                public sealed class SmsSender : ISender
                {
                    public Task SendAsync(string text, CancellationToken cancellationToken) => Task.CompletedTask;
                }

                public sealed class GatedSender(ISender inner, IGate gate) : ISender
                {
                    public Task SendAsync(string text, CancellationToken cancellationToken)
                    {
                        if (!gate.Allows())
                        {
                            return Task.CompletedTask;
                        }

                        return inner.SendAsync(text, cancellationToken);
                    }
                }

                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/send", Handle);

                    private static Task Handle(ISender sender, CancellationToken ct) => sender.SendAsync("hi", ct);
                }
            }
            """;

        var card = Fixture.CardOf(Fixture.Trace(source), "Endpoint.Handle");

        var send = Assert.Single(card.Effects);
        Assert.Equal("Sends ISender.SendAsync when !(!gate.Allows())", Fixture.Describe(send));
        Assert.Contains("GatedSender.SendAsync", send.Via[^1], StringComparison.Ordinal);
    }

    // The recorder puts its stand-in around every marked registration and passes the call on, so it sees the marked calls
    // the class behind a marked interface makes itself.
    [Fact]
    public void Trace_ImplementationOfAMarkedInterface_ListsWhatItDoesBesideTheMarkedCall()
    {
        var source = """
            namespace Fixture
            {
                public static class SendErrors
                {
                    public static readonly Error Rejected = new("rejected");
                }

                [Outbound(OutboundKind.Sends)]
                public interface ISender
                {
                    Task<Error?> SendAsync(string text, CancellationToken cancellationToken);
                }

                [Outbound(OutboundKind.Sends)]
                public interface IAudit
                {
                    Task SendAsync(string note);
                }

                public sealed class SmsSender(IAudit audit) : ISender
                {
                    public async Task<Error?> SendAsync(string text, CancellationToken cancellationToken)
                    {
                        await audit.SendAsync(text);
                        return text.Length == 0 ? SendErrors.Rejected : null;
                    }
                }

                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/send", Handle);

                    private static Task<Error?> Handle(ISender sender, string text, CancellationToken ct) => sender.SendAsync(text, ct);
                }
            }
            """;
        var card = Fixture.CardOf(Fixture.Trace(source), "Endpoint.Handle");

        Assert.Equal(
            ["Sends ISender.SendAsync", "Sends IAudit.SendAsync", "Refuses SendErrors.Rejected when text.Length == 0"],
            Fixture.Lines(card));
    }

    [Fact]
    public void Trace_ListedStaticHelperWithATypeArgumentTarget_NamesTheTableItWrites()
    {
        var source = """
            namespace Fixture
            {
                public sealed class Summary
                {
                }

                [Outbound(OutboundKind.Upserts)]
                public static class UpsertExtensions
                {
                    public static Task UpsertAsync<T>(this List<T> rows, long version) => Task.CompletedTask;
                }

                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/project", Handle);

                    private static Task Handle(List<Summary> rows) => rows.UpsertAsync(1);
                }
            }
            """;
        var card = Fixture.CardOf(Fixture.Trace(source), "Endpoint.Handle");

        Assert.Equal(["Upserts Summary"], Fixture.Lines(card));
    }

    [Fact]
    public void Trace_DbSetAddAndRemove_AreAnInsertAndADeleteOfTheEntity()
    {
        var source = """
            namespace Fixture
            {
                public sealed class Summary
                {
                }

                public sealed class DbSet<T>
                {
                    public void Add(T row)
                    {
                    }

                    public void Remove(T row)
                    {
                    }
                }

                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/swap", Handle);

                    private static void Handle(DbSet<Summary> rows, Summary old, Summary fresh)
                    {
                        rows.Remove(old);
                        rows.Add(fresh);
                    }
                }
            }
            """;

        var card = Fixture.CardOf(Fixture.Trace(source), "Endpoint.Handle");

        Assert.Equal(["Deletes Summary", "Inserts Summary"], Fixture.Lines(card));
    }

    [Theory]
    [InlineData("ExecuteSqlInterpolatedAsync")]
    [InlineData("ExecuteNonQueryAsync")]
    [InlineData("ExecuteSqlRaw")]
    public void Trace_SqlWrittenByHand_IsABulkSqlEffectNamedAfterTheCall(string method)
    {
        var source = $$"""
            namespace Fixture
            {
                public static class DatabaseExtensions
                {
                    public static Task<int> {{method}}(this object database, string sql, CancellationToken cancellationToken) =>
                        Task.FromResult(0);
                }

                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/count", Handle);

                    private static Task<int> Handle(object database, CancellationToken ct) => database.{{method}}("update", ct);
                }
            }
            """;

        var card = Fixture.CardOf(Fixture.Trace(source), "Endpoint.Handle");

        Assert.Equal([$"BulkSql {method}"], Fixture.Lines(card));
    }

    [Fact]
    public void Trace_MethodGroupPassedAsADelegate_IsFollowedLikeACall()
    {
        var source = """
            namespace Fixture.Domain
            {
                public sealed class Album
                {
                    private readonly List<string> _photos = [];

                    public void RemoveAll() => _photos.Clear();
                }
            }

            namespace Fixture
            {
                using Fixture.Domain;

                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/clear", Handle);

                    private static void Run(Action action) => action();

                    private static void Handle(Album album) => Run(album.RemoveAll);
                }
            }
            """;

        var card = Fixture.CardOf(Fixture.Trace(source), "Endpoint.Handle");

        Assert.Equal(["Mutates _photos.Clear"], Fixture.Lines(card));
    }

    [Fact]
    public void Trace_CodeOfAProjectNamedCommon_IsNotWalked()
    {
        const string library = """
            namespace Common.Lib
            {
                public static class LibErrors
                {
                    public static readonly Error Always = new("always");
                }

                public static class Helper
                {
                    public static Error? Check() => LibErrors.Always;
                }
            }
            """;
        const string app = """
            using Common.Lib;
            using Platform;

            namespace Fixture
            {
                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/check", Handle);

                    private static Error? Handle() => Helper.Check();
                }
            }
            """;

        var (cards, _) = Fixture.Trace([("Common.Lib", library), ("App", app)]);

        Assert.Empty(Fixture.CardOf(cards, "Endpoint.Handle").Effects);
    }

    [Fact]
    public void Trace_Refusal_CarriesTheKeyItsErrorAnswersWith()
    {
        const string source = """
            namespace Fixture
            {
                public sealed class Error
                {
                    public required string Key { get; init; }

                    public static Error NotFound(string name) => new() { Key = nameof(NotFound) };
                }

                public static class ShopErrors
                {
                    public static readonly Error AlreadyExists = new() { Key = "ShopAlreadyExists" };

                    public static readonly Error Closed = new() { Key = nameof(Closed) };

                    public static Error Missing(string id) => Error.NotFound(id);
                }

                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/do", Handle);

                    private static Error Handle(int n) =>
                        n switch { 1 => ShopErrors.AlreadyExists, 2 => ShopErrors.Closed, _ => ShopErrors.Missing("x") };
                }
            }
            """;

        var card = Fixture.CardOf(Fixture.Trace(source), "Endpoint.Handle");

        Assert.Equal(["ShopAlreadyExists", "Closed", "NotFound"], card.Effects.Select(e => e.ErrorKey));
    }

    [Theory]
    [InlineData("nameof(ShopErrors.Closed).Length > 0")]
    [InlineData("error == ShopErrors.Closed")]
    [InlineData("error.Code is nameof(ShopErrors.Closed)")]
    public void Trace_ErrorThatIsOnlyNamedOrCompared_IsNoRefusal(string expression)
    {
        var source = $$"""
            namespace Fixture
            {
                public static class ShopErrors
                {
                    public static readonly Error Closed = new(nameof(Closed));
                }

                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/do", Handle);

                    private static bool Handle(Error error) => {{expression}};
                }
            }
            """;

        Assert.Empty(Fixture.CardOf(Fixture.Trace(source), "Endpoint.Handle").Effects);
    }
}
