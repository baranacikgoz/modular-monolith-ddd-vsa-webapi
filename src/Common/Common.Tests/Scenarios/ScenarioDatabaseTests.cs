using System.Text.Json;
using Common.Domain.ResultMonad;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;
using Xunit;

namespace Common.Tests.Scenarios;

#pragma warning disable CA1707 // Remove the underscores from member name

/// <summary>A database with a model that has every way of holding a value: a column, an owned value, an owned collection and a complex value.</summary>
public sealed class ScenarioDatabase : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder(TestImages.Postgres).Build();

    public string ConnectionString => _container.GetConnectionString();

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();
        await using var context = new ScenarioDatabaseTests.ShopContext(
            new DbContextOptionsBuilder<ScenarioDatabaseTests.ShopContext>().UseNpgsql(ConnectionString).Options);
        await context.Database.EnsureCreatedAsync();
    }

    public async ValueTask DisposeAsync()
    {
        await _container.DisposeAsync();
    }
}

/// <summary>
///     A record says what the database holds after the act: nothing of a save that failed or was rolled back, the set-based
///     statements that pass by the change tracker, and an owned or complex value as part of the row that owns it.
/// </summary>
public sealed class ScenarioDatabaseTests(ScenarioDatabase database) : IClassFixture<ScenarioDatabase>, IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "scenario-database-" + Guid.NewGuid().ToString("N"), "scenarios");

    public void Dispose()
    {
        var parent = Path.GetDirectoryName(_root)!;
        if (Directory.Exists(parent))
        {
            Directory.Delete(parent, recursive: true);
        }
    }

    [Fact]
    public async Task Save_ThatFails_IsNotRecorded()
    {
        var id = await OpenShopAsync();

        var rows = await RowsOfAsync(async context =>
        {
            context.Add(NewShop(id));
            await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
        });

        Assert.Empty(rows);
    }

    [Fact]
    public async Task Save_InATransactionThatIsRolledBack_IsNotRecorded()
    {
        var rows = await RowsOfAsync(async context =>
        {
            await using var transaction = await context.Database.BeginTransactionAsync();
            context.Add(NewShop(Guid.NewGuid()));
            await context.SaveChangesAsync();
            await transaction.RollbackAsync();
        });

        Assert.Empty(rows);
    }

    [Fact]
    public async Task Save_InATransactionThatIsLeftUncommitted_IsNotRecorded()
    {
        var rows = await RowsOfAsync(async context =>
        {
            await using var transaction = await context.Database.BeginTransactionAsync();
            context.Add(NewShop(Guid.NewGuid()));
            await context.SaveChangesAsync();
        });

        Assert.Empty(rows);
    }

    [Fact]
    public async Task Save_InATransactionThatIsCommitted_IsRecorded()
    {
        var rows = await RowsOfAsync(async context =>
        {
            await using var transaction = await context.Database.BeginTransactionAsync();
            context.Add(NewShop(Guid.NewGuid()));
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
        });

        Assert.Equal(["Shop Added: Front.IsLit=False, Status=Open"], rows);
    }

    [Fact]
    public async Task BulkDelete_IsRecordedAsADeletionOfTheEntity()
    {
        var id = await OpenShopAsync();

        var rows = await RowsOfAsync(context => context.Shops.Where(s => s.Id == id).ExecuteDeleteAsync());

        Assert.Equal(["Shop Deleted"], rows);
    }

    [Theory]
    [InlineData(false, false, new[] { "Shop Deleted" })]
    [InlineData(true, false, new[] { "Shelf Deleted", "Shop Deleted" })]
    [InlineData(true, true, new[] { "Crate Deleted", "Shelf Deleted", "Shop Deleted" })]
    public async Task BulkDelete_AlsoRecordsTheRowsTheDatabaseDeletesWithIt_WhereThereAreSome(bool shelf, bool crate, string[] expected)
    {
        var id = await StockShopAsync(shelf, crate);

        var rows = await RowsOfAsync(context => context.Shops.Where(s => s.Id == id).ExecuteDeleteAsync());

        Assert.Equal(expected, rows.OrderBy(r => r, StringComparer.Ordinal));
    }

    [Fact]
    public async Task Save_ThatMovesADependentAwayFromARemovedRow_DoesNotRecordItAsDeleted()
    {
        var id = await StockShopAsync(shelf: true, crate: true);
        var other = await OpenShopAsync();

        var rows = await RowsOfAsync(async context =>
        {
            (await context.Shelves.SingleAsync(s => s.ShopId == id)).ShopId = other;
            context.Remove(await context.Shops.SingleAsync(s => s.Id == id));
            await context.SaveChangesAsync();
        });

        Assert.Equal(
            ["Shelf Modified: ShopId", "Shop Deleted: Front.IsLit=False, Status=Open"],
            rows.OrderBy(r => r, StringComparer.Ordinal));
    }

    // A tag puts a comment in front of the statement, and a list of ids is one parameter that holds them all.
    [Fact]
    public async Task BulkDelete_TaggedAndOverAListOfIds_AlsoRecordsTheRowsTheDatabaseDeletesWithIt()
    {
        var ids = new List<Guid> { await StockShopAsync(shelf: true, crate: false), Guid.NewGuid() };

        var rows = await RowsOfAsync(context => context.Shops.TagWith("close").Where(s => ids.Contains(s.Id)).ExecuteDeleteAsync());

        Assert.Equal(["Shelf Deleted", "Shop Deleted"], rows.OrderBy(r => r, StringComparer.Ordinal));
    }

    [Theory]
    [InlineData(false, false, new[] { "Shop Deleted: Front.IsLit=False, Status=Open" })]
    [InlineData(true, false, new[] { "Shelf Deleted", "Shop Deleted: Front.IsLit=False, Status=Open" })]
    [InlineData(true, true, new[] { "Crate Deleted", "Shelf Deleted", "Shop Deleted: Front.IsLit=False, Status=Open" })]
    public async Task Save_OfARemovedRow_AlsoRecordsTheRowsTheDatabaseDeletesWithIt_WhereThereAreSome(bool shelf, bool crate, string[] expected)
    {
        var id = await StockShopAsync(shelf, crate);

        var rows = await RowsOfAsync(async context =>
        {
            context.Remove(await context.Shops.SingleAsync(s => s.Id == id));
            await context.SaveChangesAsync();
        });

        Assert.Equal(expected, rows.OrderBy(r => r, StringComparer.Ordinal));
    }

    [Fact]
    public async Task BulkStatement_ThatMatchesNoRow_IsNotRecorded()
    {
        var rows = await RowsOfAsync(context => context.Shops.Where(s => s.Id == Guid.Empty).ExecuteDeleteAsync());

        Assert.Empty(rows);
    }

    [Fact]
    public async Task BulkUpdate_IsRecordedAsAModificationOfItsProperties()
    {
        var id = await OpenShopAsync();
        var name = "Second";

        var rows = await RowsOfAsync(context => context.Shops
            .TagWith("close")
            .Where(s => s.Id == id)
            .ExecuteUpdateAsync(set => set
                .SetProperty(s => s.Name, name)
                .SetProperty(s => s.Status, ShopStatus.Closed)
                .SetProperty(s => s.Price.Amount, s => s.Price.Amount + 1)));

        Assert.Equal(["Shop Modified: Name, Price, Status=Closed"], rows);
    }

    [Fact]
    public async Task BulkUpdate_InATransactionThatIsRolledBack_IsNotRecorded()
    {
        var id = await OpenShopAsync();

        var rows = await RowsOfAsync(async context =>
        {
            await using var transaction = await context.Database.BeginTransactionAsync();
            await context.Shops.Where(s => s.Id == id).ExecuteUpdateAsync(set => set.SetProperty(s => s.Name, "Second"));
            await transaction.RollbackAsync();
        });

        Assert.Empty(rows);
    }

    [Theory]
    [InlineData("replaced", "Shop Modified: Front, Front.IsLit=True")]
    [InlineData("changed in place", "Shop Modified: Front")]
    [InlineData("tag added", "Shop Modified: Tags")]
    [InlineData("tag removed", "Shop Modified: Tags")]
    [InlineData("complex replaced", "Shop Modified: Price")]
    [InlineData("name and front", "Shop Modified: Front, Name")]
    [InlineData("shop removed", "Shop Deleted: Front.IsLit=False, Status=Open")]
    public async Task OwnedAndComplexValue_IsRecordedAsPartOfTheRowThatOwnsIt(string change, string row)
    {
        var id = await OpenShopAsync();

        var rows = await RowsOfAsync(async context =>
        {
            var shop = await context.Shops.SingleAsync(s => s.Id == id);
            switch (change)
            {
                case "replaced":
                    shop.Front = new Front { Sign = "New", IsLit = true };
                    break;
                case "changed in place":
                    shop.Front.Sign = "New";
                    break;
                case "tag added":
                    shop.Tags.Add(new Tag { Label = "second" });
                    break;
                case "tag removed":
                    shop.Tags.Clear();
                    break;
                case "complex replaced":
                    shop.Price = new Price { Amount = 2 };
                    break;
                case "name and front":
                    shop.Name = "Second";
                    shop.Front.Sign = "New";
                    break;
                default:
                    context.Remove(shop);
                    break;
            }

            await context.SaveChangesAsync();
        });

        Assert.Equal([row], rows);
    }

    [Theory]
    [InlineData("column", "ShopClosedForGood")]
    [InlineData("list", "ShopClosedForGood,ShopMovedAway")]
    [InlineData("new row", "ShopClosedForGood")]
    [InlineData("bulk parameter", "ShopClosedForGood")]
    [InlineData("bulk literal", "ShopClosedForGood")]
    [InlineData("bulk list", "ShopMovedAway")]
    [InlineData("rolled back", "")]
    [InlineData("text that is no key", "")]
    public async Task KeyOfAnError_ThatTheActStores_IsARefusal(string write, string refusals)
    {
        var id = await OpenShopAsync();
        var closed = ShopErrors.Closed.Key;
        var rejections = new List<Rejection> { new(1, ShopErrors.Moved("elsewhere").Key) };

        var record = await RecordOfAsync(async context =>
        {
            var shops = context.Shops.Where(s => s.Id == id);
            switch (write)
            {
                case "column":
                    (await shops.SingleAsync()).Failure = closed;
                    break;
                case "list":
                    (await shops.SingleAsync()).Rejections = [new Rejection(1, closed), .. rejections];
                    break;
                case "new row":
                    var shop = NewShop(Guid.NewGuid());
                    shop.Failure = closed;
                    context.Add(shop);
                    break;
                case "bulk parameter":
                    await shops.ExecuteUpdateAsync(set => set.SetProperty(s => s.Failure, closed));
                    break;
                case "bulk literal":
                    await shops.ExecuteUpdateAsync(set => set.SetProperty(s => s.Failure, "ShopClosedForGood"));
                    break;
                case "bulk list":
                    await shops.ExecuteUpdateAsync(set => set.SetProperty(s => s.Rejections, rejections));
                    break;
                case "rolled back":
                    await using (var transaction = await context.Database.BeginTransactionAsync())
                    {
                        (await shops.SingleAsync()).Failure = closed;
                        await context.SaveChangesAsync();
                        await transaction.RollbackAsync();
                    }

                    return;
                default:
                    (await shops.SingleAsync()).Failure = "[closed for lunch";
                    break;
            }

            await context.SaveChangesAsync();
        });

        var recorded = record.TryGetProperty("refusals", out var keys)
            ? string.Join(',', keys.EnumerateArray().Select(k => k.GetString()))
            : "";
        Assert.Equal(refusals, recorded);
    }

    [Theory]
    [InlineData("query")]
    [InlineData("first by another column")]
    [InlineData("set-based")]
    [InlineData("raw")]
    public async Task Query_WithoutATag_IsAProblemOfTheAct(string kind)
    {
        var problems = await ProblemsOfAsync(async context =>
        {
            switch (kind)
            {
                case "query":
                    await context.Shops.AnyAsync();
                    break;
                case "first by another column":
                    var name = "First";
                    await context.Shops.FirstOrDefaultAsync(s => s.Name == name);
                    break;
                case "set-based":
                    await context.Shops.Where(s => s.Id == Guid.Empty).ExecuteDeleteAsync();
                    break;
                default:
                    await context.Database.ExecuteSqlRawAsync("""UPDATE "Shops" SET "Name" = 'x' WHERE false""");
                    break;
            }
        });

        Assert.Contains("without a tag", Assert.Single(problems), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Query_WithATag_AndWhatCannotCarryOne_AreNoProblemOfTheAct()
    {
        var problems = await ProblemsOfAsync(async context =>
        {
            await context.Shops.TagWithCallSite().AnyAsync();
            await context.Shops.TagWithCallSite().Where(s => s.Id == Guid.Empty).ExecuteDeleteAsync();
            await context.Database.ExecuteSqlRawAsync("""-- close""" + "\n" + """UPDATE "Shops" SET "Name" = 'x' WHERE false""");
            await context.Shops.FindAsync(Guid.NewGuid());
            await context.Shops.TagWithCallSite().ExecuteUpdateAsync(set => set.SetProperty(s => s.Name, "Second"));
            context.Add(NewShop(Guid.NewGuid()));
            await context.SaveChangesAsync();
        });

        Assert.Empty(problems);
    }

    private static Shop NewShop(Guid id) => new()
    {
        Id = id,
        Name = "First",
        Status = ShopStatus.Open,
        Front = new Front { Sign = "Sign", IsLit = false },
        Price = new Price { Amount = 1 },
        Tags = { new Tag { Label = "first" } }
    };

    // A shop with a shelf, and a crate on it: what the database deletes when the shop goes.
    private async Task<Guid> StockShopAsync(bool shelf, bool crate)
    {
        await using var context = Context(null);
        var shop = NewShop(Guid.NewGuid());
        context.Add(shop);
        var shelfId = Guid.NewGuid();
        if (shelf)
        {
            context.Add(new Shelf { Id = shelfId, ShopId = shop.Id });
        }

        if (crate)
        {
            await context.SaveChangesAsync();
            context.Add(new Crate { Id = Guid.NewGuid(), ShelfId = shelfId });
        }

        await context.SaveChangesAsync();
        return shop.Id;
    }

    private async Task<Guid> OpenShopAsync()
    {
        await using var context = Context(null);
        var shop = NewShop(Guid.NewGuid());
        context.Add(shop);
        await context.SaveChangesAsync();
        return shop.Id;
    }

    /// <summary>The rows that the record of an act holds, the act being what <paramref name="act" /> does to the database.</summary>
    private async Task<IReadOnlyList<string>> RowsOfAsync(Func<ShopContext, Task> act)
    {
        var record = await RecordOfAsync(act);
        return [.. record.GetProperty("rows").EnumerateArray().Select(r => r.GetString()!)];
    }

    private async Task<IReadOnlyList<string>> ProblemsOfAsync(Func<ShopContext, Task> act)
    {
        var log = new ScenarioLog(new ScenarioStore(_root, update: true));
        await RunAsync(log, act);
        return log.Drain();
    }

    private async Task RunAsync(ScenarioLog log, Func<ShopContext, Task> act)
    {
        await using var context = Context(new ScenarioDatabaseRecorder(log));
        using (log.Begin("Shop.Tests", "T"))
        using (log.EnterEntry("sweep Shop"))
        {
            await act(context);
        }
    }

    private async Task<JsonElement> RecordOfAsync(Func<ShopContext, Task> act)
    {
        var log = new ScenarioLog(new ScenarioStore(_root, update: true));
        await RunAsync(log, act);

        // What is recorded is told by the statement, whether or not it says who sent it.
        Assert.DoesNotContain(log.Drain(), problem => !problem.Contains("without a tag", StringComparison.Ordinal));
        using var file = JsonDocument.Parse(
            await File.ReadAllTextAsync(Path.Combine(_root, "Shop.Tests", ScenarioStore.FileName("sweep Shop"))));
        return file.RootElement.GetProperty("scenarios")[0].Clone();
    }

    private ShopContext Context(ScenarioDatabaseRecorder? recorder)
    {
        var options = new DbContextOptionsBuilder<ShopContext>().UseNpgsql(database.ConnectionString);
        if (recorder is not null)
        {
            options.AddInterceptors(recorder.Interceptors);
        }

        return new ShopContext(options.Options);
    }

    internal enum ShopStatus
    {
        Open,
        Closed
    }

    internal sealed class Shop
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = "";
        public ShopStatus Status { get; set; }
        public Front Front { get; set; } = new();
        public Price Price { get; set; } = new();
        public ICollection<Tag> Tags { get; } = [];
        public string? Failure { get; set; }
        public List<Rejection> Rejections { get; set; } = [];
    }

    internal sealed record Rejection(int Line, string Reason);

    internal static class ShopErrors
    {
        public static readonly Error Closed = new() { Key = "ShopClosedForGood" };

        public static Error Moved(string to) => new() { Key = "ShopMovedAway", Value = to };
    }

    internal sealed class Front
    {
        public string Sign { get; set; } = "";
        public bool IsLit { get; set; }
    }

    internal sealed class Price
    {
        public int Amount { get; set; }
    }

    internal sealed class Shelf
    {
        public Guid Id { get; set; }
        public Guid ShopId { get; set; }
    }

    internal sealed class Crate
    {
        public Guid Id { get; set; }
        public Guid ShelfId { get; set; }
    }

    internal sealed class Tag
    {
        public string Label { get; set; } = "";
    }

    internal sealed class ShopContext(DbContextOptions<ShopContext> options) : DbContext(options)
    {
        public DbSet<Shop> Shops => Set<Shop>();

        public DbSet<Shelf> Shelves => Set<Shelf>();

        public DbSet<Crate> Crates => Set<Crate>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Shelf>().HasOne<Shop>().WithMany().HasForeignKey(s => s.ShopId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Crate>().HasOne<Shelf>().WithMany().HasForeignKey(c => c.ShelfId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Shop>(shop =>
            {
                shop.OwnsOne(s => s.Front);
                shop.OwnsMany(s => s.Tags);
                shop.ComplexProperty(s => s.Price);
                shop.Property(s => s.Rejections).HasColumnType("jsonb").HasConversion(
                    rejections => JsonSerializer.Serialize(rejections, JsonSerializerOptions.Web),
                    json => JsonSerializer.Deserialize<List<Rejection>>(json, JsonSerializerOptions.Web)!);
            });
        }
    }
}
