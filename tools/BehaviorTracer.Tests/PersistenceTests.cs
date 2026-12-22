using BehaviorTracer.Tests.Support;
using Xunit;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace BehaviorTracer.Tests;

/// <summary>The rows a change of the domain model writes, as the mapping of the object-relational mapper decides them.</summary>
public class PersistenceTests
{
    /// <summary>Stand-ins for the parts of Entity Framework Core the tracer reads the mapping from.</summary>
    private const string Orm = """
        namespace Microsoft.EntityFrameworkCore
        {
            using Microsoft.EntityFrameworkCore.Metadata.Builders;

            public enum DeleteBehavior { Cascade, ClientCascade, Restrict }

            public abstract class DbSet<T>
            {
                public abstract void Add(T row);

                public abstract void AddRange(params T[] rows);

                public abstract void AddRange(IEnumerable<T> rows);

                public abstract void Remove(T row);

                public abstract void RemoveRange(IEnumerable<T> rows);
            }

            public interface IEntityTypeConfiguration<T>
            {
                void Configure(EntityTypeBuilder<T> builder);
            }

            public static class EntityFrameworkQueryableExtensions
            {
                public static System.Linq.IQueryable<T> TagWith<T>(this System.Linq.IQueryable<T> rows, string tag) => rows;

                public static Task<int> ExecuteSqlRawAsync<T>(this System.Linq.IQueryable<T> rows, string sql) => Task.FromResult(0);

                public static int ExecuteDelete<T>(this System.Linq.IQueryable<T> rows) => 0;

                public static Task<int> ExecuteDeleteAsync<T>(this System.Linq.IQueryable<T> rows) => Task.FromResult(0);

                public static Task<int> ExecuteUpdateAsync<T>(
                    this System.Linq.IQueryable<T> rows, Action<Microsoft.EntityFrameworkCore.Query.UpdateSettersBuilder<T>> setters) => Task.FromResult(0);
            }
        }

        namespace Microsoft.EntityFrameworkCore.Query
        {
            public sealed class UpdateSettersBuilder<T>
            {
                public UpdateSettersBuilder<T> SetProperty<TValue>(Func<T, TValue> property, TValue value) => this;
            }
        }

        namespace Microsoft.EntityFrameworkCore.Metadata.Builders
        {
            public sealed class EntityTypeBuilder<T>
            {
                public EntityTypeBuilder<T> OwnsOne<TOwned>(Func<T, TOwned?> property) => this;

                public EntityTypeBuilder<T> OwnsMany<TOwned>(Func<T, IEnumerable<TOwned>?> property) => this;

                public EntityTypeBuilder<T> OwnsOne<TOwned>(Func<T, TOwned?> property, Action<OwnedNavigationBuilder<T, TOwned>> owned) => this;

                public EntityTypeBuilder<T> ComplexProperty<TComplex>(Func<T, TComplex?> property) => this;

                public PropertyBuilder<TProperty> Property<TProperty>(Func<T, TProperty> property) => new();

                public CollectionNavigationBuilder<T, TRelated> HasMany<TRelated>(Func<T, IEnumerable<TRelated>?> property) => new();

                public ReferenceNavigationBuilder<T, TRelated> HasOne<TRelated>(Func<T, TRelated?>? property = null) => new();
            }

            public sealed class PropertyBuilder<TProperty>
            {
                public PropertyBuilder<TProperty> HasColumnType(string type) => this;

                public PropertyBuilder<TProperty> HasConversion<TProvider>(Func<TProperty, TProvider> to, Func<TProvider, TProperty> from) => this;
            }

            public sealed class OwnedNavigationBuilder<TOwner, TDependent>
            {
                public OwnedNavigationBuilder<TOwner, TDependent> OwnsOne<TOwned>(Func<TDependent, TOwned?> property) => this;
            }

            public sealed class CollectionNavigationBuilder<T, TRelated>
            {
                public RelationshipBuilder<T, TRelated> WithOne() => new();
            }

            public sealed class ReferenceNavigationBuilder<T, TRelated>
            {
                public RelationshipBuilder<TRelated, T> WithMany(Func<TRelated, IEnumerable<T>>? property = null) => new();

                public OneToOneBuilder<T, TRelated> WithOne() => new();
            }

            public sealed class RelationshipBuilder<TPrincipal, TDependent>
            {
                public RelationshipBuilder<TPrincipal, TDependent> HasForeignKey(Func<TDependent, object?> key) => this;

                public RelationshipBuilder<TPrincipal, TDependent> OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior behavior) => this;
            }

            public sealed class OneToOneBuilder<T, TRelated>
            {
                public OneToOneBuilder<T, TRelated> HasForeignKey<TDependent>(Func<TDependent, object?> key) => this;
            }
        }
        """;

    private const string Shop = """
        namespace Fixture.Domain
        {
            public sealed record Address(string City);

            public sealed record Size(int Width);

            public sealed class Image
            {
                public string Key { get; private set; } = "";
            }

            public sealed class Review
            {
                public Guid ProductId { get; private set; }
            }

            public sealed class Product
            {
                private readonly List<Image> _images = [];
                private readonly List<Review> _reviews = [];

                public Guid StoreId { get; private set; }

                public Store? Store { get; set; }

                public Size? Size { get; private set; }

                public IReadOnlyList<Image> Images => _images;

                public IReadOnlyList<Review> Reviews => _reviews;
            }

            public sealed class Sign
            {
            }

            public sealed class Store
            {
                private readonly List<Product> _products = [];

                public Address? Address { get; private set; }

                public Sign? Sign { get; private set; }

                public void Hang() => Sign = new Sign();

                public void TakeDown() => Sign = null;

                public IReadOnlyList<Product> Products => _products;

                public void Add(Product product) => _products.Add(product);

                public void Remove(Product product) => _products.Remove(product);

                public void MoveTo(string city) => Address = new Address(city);

                public void Close() => Address = null;

                public static Store Open(string city) => new() { Address = new Address(city) };
            }
        }

        namespace Fixture.Persistence
        {
            using Fixture.Domain;
            using Microsoft.EntityFrameworkCore;
            using Microsoft.EntityFrameworkCore.Metadata.Builders;

            public sealed class StoreConfiguration : IEntityTypeConfiguration<Store>
            {
                public void Configure(EntityTypeBuilder<Store> builder)
                {
                    builder.OwnsOne(s => s.Address);
                    builder.HasOne(s => s.Sign).WithOne().HasForeignKey<Sign>(sign => sign);
                }
            }

            public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
            {
                public void Configure(EntityTypeBuilder<Product> builder)
                {
                    builder.HasOne(p => p.Store).WithMany(s => s.Products).HasForeignKey(p => p.StoreId);
                    builder.HasMany(p => p.Images).WithOne();
                    builder.HasMany(p => p.Reviews).WithOne().HasForeignKey(r => r.ProductId).OnDelete(DeleteBehavior.Restrict);
                    builder.OwnsOne(p => p.Size);
                }
            }
        }
        """;

    private static IReadOnlyList<string> LinesOf(string model, string handler)
    {
        var source = $$"""
            {{Orm}}
            {{model}}
            namespace Fixture
            {
                using System.Linq;
                using Fixture.Domain;
                using Microsoft.EntityFrameworkCore;

                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/do", Handle);

                    {{handler}}
                }
            }
            """;

        return Fixture.Lines(Fixture.CardOf(Fixture.Trace(source), "Endpoint.Handle"));
    }

    [Fact]
    public void Trace_OwnedValueReplaced_IsAWriteOfTheMemberThatHoldsIt()
    {
        var lines = LinesOf(Shop, """private static void Handle(Store store) => store.MoveTo("x");""");

        Assert.Equal(["Writes Store.Address"], lines);
    }

    [Fact]
    public void Trace_OwnedValueSetToNull_IsAWriteOfTheMemberThatHeldIt()
    {
        var lines = LinesOf(Shop, "private static void Handle(Store store) => store.Close();");

        Assert.Equal(["Writes Store.Address = null"], lines);
    }

    [Fact]
    public void Trace_OwnedValueOfANewRow_IsAWriteOfTheMemberThatTakesIt()
    {
        var lines = LinesOf(Shop, """private static void Handle() => Store.Open("x");""");

        Assert.Equal(["Writes Store.Address"], lines);
    }

    [Theory]
    [InlineData("new Price(2)", "OwnsOne")]
    [InlineData("new Price(1) { Amount = 2 }", "OwnsOne")]
    [InlineData("new Price(2)", "ComplexProperty")]
    public void Trace_ValueThatIsOnlyBuilt_WritesNothing(string value, string mapping)
    {
        var model = """
            namespace Fixture.Domain
            {
                public sealed class Price
                {
                    public Price(int amount) => Amount = amount;

                    public int Amount { get; set; }
                }

                public sealed class Offer
                {
                    public Price? Price { get; private set; }
                }
            }

            namespace Fixture.Persistence
            {
                using Fixture.Domain;
                using Microsoft.EntityFrameworkCore;
                using Microsoft.EntityFrameworkCore.Metadata.Builders;

                public sealed class OfferConfiguration : IEntityTypeConfiguration<Offer>
                {
                    public void Configure(EntityTypeBuilder<Offer> builder) => builder.OwnsOne(o => o.Price);
                }
            }
            """.Replace("OwnsOne", mapping, StringComparison.Ordinal);

        var lines = LinesOf(model, $"private static int Handle() => ({value}).Amount;");

        Assert.Empty(lines);
    }

    [Theory]
    [InlineData("var store = new Store(); store.Hang();", "Inserts Sign")]
    [InlineData("var store = new Store(); store.TakeDown();", null)]
    [InlineData("new Store().TakeDown();", null)]
    [InlineData("var store = new Store(); store.Shut();", null)]
    public void Trace_ChangeOfAnObjectJustCreated_DeletesNothing(string statements, string? insert)
    {
        var model = Shop.Replace(
            "public void TakeDown() => Sign = null;",
            "public void TakeDown() => Sign = null;\n public void Shut() => TakeDown();",
            StringComparison.Ordinal);

        var lines = LinesOf(model, $"private static void Handle() {{ {statements} }}");

        Assert.Equal(insert is null ? [] : [insert], lines);
    }

    [Fact]
    public void Trace_CollectionOfAnObjectJustCreated_LosesNoRow()
    {
        var model = Shop.Replace(
            "public void Remove(Product product) => _products.Remove(product);",
            "public void Remove(Product product) => _products.Remove(product);\n public static Store With(Product product) { var store = new Store(); store.Remove(product); return store; }",
            StringComparison.Ordinal);

        var lines = LinesOf(model, "private static void Handle(Product product) => Store.With(product);");

        Assert.Equal(["Mutates _products.Remove"], lines);
    }

    private const string Venue = """
        namespace Fixture.Domain
        {
            public sealed class Address
            {
                public string City { get; set; } = "";

                public void Rename(string city) => City = city;
            }

            public sealed class Profile
            {
                public Address? Address { get; set; }
            }

            public sealed class Tag
            {
            }

            public sealed class Venue
            {
                private readonly List<Tag> _tags = [];

                public Address? Address { get; private set; }

                public Profile? Profile { get; private set; }

                public IReadOnlyList<Tag> Tags => _tags;

                public void Tag(Tag tag) => _tags.Add(tag);

                public void Untag() => _tags.Clear();

                public void Move(string city) => Address!.City = city;

                public void Relocate(string city) => Profile!.Address = new Address { City = city };
            }
        }

        namespace Fixture.Persistence
        {
            using Fixture.Domain;
            using Microsoft.EntityFrameworkCore;
            using Microsoft.EntityFrameworkCore.Metadata.Builders;

            public sealed class VenueConfiguration : IEntityTypeConfiguration<Venue>
            {
                public void Configure(EntityTypeBuilder<Venue> builder)
                {
                    builder.OwnsOne(v => v.Address);
                    builder.OwnsOne(v => v.Profile, profile => profile.OwnsOne(p => p.Address));
                    builder.OwnsMany(v => v.Tags);
                }
            }
        }
        """;

    [Theory]
    [InlineData("venue.Tag(new Tag())", new[] { "Mutates _tags.Add", "Writes Venue.Tags" })]
    [InlineData("venue.Untag()", new[] { "Mutates _tags.Clear", "Writes Venue.Tags" })]
    [InlineData("venue.Move(\"x\")", new[] { "Writes Venue.Address" })]
    [InlineData("venue.Address!.Rename(\"x\")", new[] { "Writes Venue.Address" })]
    [InlineData("venue.Profile!.Address!.City = \"x\"", new[] { "Writes Venue.Profile" })]
    [InlineData("venue.Relocate(\"x\")", new[] { "Writes Venue.Profile" })]
    public void Trace_ChangeOfAValueAnEntityOwns_IsAWriteOfTheMemberThatHoldsIt(string statement, string[] expected)
    {
        var lines = LinesOf(Venue, $"private static void Handle(Venue venue) {{ {statement}; }}");

        Assert.Equal(expected, lines.Select(l => l.Split(" = ")[0]));
    }

    // The database deletes along with a row what its own constraints cascade. A client cascade is the work of the change
    // tracker, which a set-based statement never reaches.
    [Fact]
    public void Trace_SetBasedDelete_AlsoDeletesWhatTheDatabaseCascadesTo()
    {
        const string model = """
            namespace Fixture.Domain
            {
                public sealed class Photo
                {
                    public Guid AlbumId { get; set; }

                    public IReadOnlyCollection<Heart> Hearts { get; } = [];
                }

                public sealed class Heart
                {
                    public Guid PhotoId { get; set; }
                }

                public sealed class Draft
                {
                    public Guid AlbumId { get; set; }
                }

                public sealed class Album
                {
                    public IReadOnlyCollection<Photo> Photos { get; } = [];

                    public IReadOnlyCollection<Draft> Drafts { get; } = [];
                }
            }

            namespace Fixture.Persistence
            {
                using Fixture.Domain;
                using Microsoft.EntityFrameworkCore;
                using Microsoft.EntityFrameworkCore.Metadata.Builders;

                public sealed class AlbumConfiguration : IEntityTypeConfiguration<Album>
                {
                    public void Configure(EntityTypeBuilder<Album> builder)
                    {
                        builder.HasMany(album => album.Photos).WithOne().HasForeignKey(photo => photo.AlbumId);
                        builder.HasMany(album => album.Drafts)
                            .WithOne()
                            .HasForeignKey(draft => draft.AlbumId)
                            .OnDelete(DeleteBehavior.ClientCascade);
                    }
                }

                public sealed class PhotoConfiguration : IEntityTypeConfiguration<Photo>
                {
                    public void Configure(EntityTypeBuilder<Photo> builder)
                    {
                        builder.HasMany(photo => photo.Hearts)
                            .WithOne()
                            .HasForeignKey(heart => heart.PhotoId)
                            .OnDelete(DeleteBehavior.Cascade);
                    }
                }
            }

            """;

        var lines = LinesOf(model, "private static Task Handle(IQueryable<Album> albums) => albums.ExecuteDeleteAsync();");

        Assert.Equal(["BulkSql ExecuteDeleteAsync", "Deletes Album", "Deletes Heart", "Deletes Photo"], lines);
    }

    [Fact]
    public void Trace_RawSqlOfThePlatform_IsItsPlumbingAndListsNothing()
    {
        const string platform = """
            using System.Linq;
            using System.Threading.Tasks;
            using Microsoft.EntityFrameworkCore;

            namespace Common.Lib
            {
                public static class Maintenance
                {
                    public static Task<int> VacuumAsync<T>(this IQueryable<T> rows) => rows.ExecuteSqlRawAsync("vacuum");
                }
            }
            """;
        const string app = """
            global using System;
            global using System.Threading.Tasks;
            global using Platform;

            namespace Fixture
            {
                using System.Linq;
                using Common.Lib;

                public sealed class Album { }

                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/run", Handle);

                    private static Task Handle(IQueryable<Album> albums) => albums.VacuumAsync();
                }
            }
            """;

        var (cards, _) = Fixture.Trace([("Orm", Orm), ("Common.Lib", platform), ("App", app)]);

        Assert.Empty(Fixture.Lines(Fixture.CardOf(cards, "Endpoint.Handle")));
    }

    [Fact]
    public void Trace_SynchronousSetBasedDelete_DeletesTheRowsToo()
    {
        const string model = """
            namespace Fixture.Domain
            {
                public sealed class Album { }
            }

            """;

        var lines = LinesOf(model, "private static int Handle(IQueryable<Album> albums) => albums.ExecuteDelete();");

        Assert.Equal(["BulkSql ExecuteDelete", "Deletes Album"], lines);
    }

    [Theory]
    [InlineData("rows.Where(v => v.Open).ExecuteDeleteAsync()", new[] { "BulkSql ExecuteDeleteAsync", "Deletes Shop" })]
    [InlineData(
        "rows.ExecuteUpdateAsync(set => set.SetProperty(v => v.Open, false).SetProperty(v => v.Front!.City, \"x\"))",
        new[] { "BulkSql ExecuteUpdateAsync", "Writes Shop.Front", "Writes Shop.Open" })]
    public void Trace_SetBasedStatement_IsAChangeOfTheRowsItTargets(string statement, string[] expected)
    {
        const string model = """
            namespace Fixture.Domain
            {
                public sealed class Front
                {
                    public string City { get; set; } = "";
                }

                public sealed class Shop
                {
                    public bool Open { get; set; }

                    public Front? Front { get; set; }
                }
            }
            """;

        var lines = LinesOf(model, $"private static Task Handle(System.Linq.IQueryable<Shop> rows) => {statement};");

        Assert.Equal(expected, lines.Select(l => l.Split(" = ")[0]).Order(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData("jobs.ClaimAsync()", "BulkSql ExecuteUpdateAsync", "Writes ImportJob.State")]
    [InlineData("housekeeping.RunAsync(jobs)", "BulkSql ExecuteDeleteAsync", "Deletes ImportJob")]
    [InlineData("Twice(jobs.ClaimAsync)", "BulkSql ExecuteUpdateAsync", "Writes ImportJob.State")]
    public void Trace_SetBasedStatementOfThePlatform_ChangesTheRowsOfTheTypeItIsBoundTo(string call, string sql, string change)
    {
        const string platform = """
            using System.Linq;
            using System.Threading.Tasks;
            using Microsoft.EntityFrameworkCore;

            namespace Common.Lib
            {
                public enum State { Queued, Done }

                public abstract class JobRow
                {
                    public State State { get; set; }
                }

                public static class Claims
                {
                    public static Task<int> ClaimAsync<TJob>(this IQueryable<TJob> jobs) where TJob : JobRow =>
                        jobs.TagWith("claim").ExecuteUpdateAsync(set => set.SetProperty(j => j.State, State.Done));
                }

                public abstract class Housekeeping<TJob> where TJob : JobRow
                {
                    public Task RunAsync(IQueryable<TJob> jobs) => PurgeAsync(jobs);

                    private Task<int> PurgeAsync(IQueryable<TJob> jobs) => jobs.ExecuteDeleteAsync();
                }
            }
            """;
        var app = $$"""
            global using System;
            global using System.Collections.Generic;
            global using System.Threading.Tasks;
            global using Platform;

            namespace Fixture
            {
                using System.Linq;
                using Common.Lib;

                public sealed class ImportJob : JobRow
                {
                }

                public sealed class ImportHousekeeping : Housekeeping<ImportJob>
                {
                }

                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/run", Handle);

                    private static Task Handle(IQueryable<ImportJob> jobs, ImportHousekeeping housekeeping) => {{call}};

                    private static Task Twice(Func<Task<int>> work) => work();
                }
            }
            """;

        var (cards, _) = Fixture.Trace([("Orm", Orm), ("Common.Lib", platform), ("App", app)]);

        Assert.Equal([sql, change], Fixture.Lines(Fixture.CardOf(cards, "Endpoint.Handle")).Select(l => l.Split(" = ")[0]));
    }

    [Fact]
    public void Trace_JobThatPagesThroughAPlatformBase_ListsTheRowsItsOverridesAddAndRemove()
    {
        const string platform = """
            using System.Collections.Generic;
            using System.Threading.Tasks;

            namespace Common.Lib
            {
                public interface IRecurringBackgroundJobs
                {
                    void AddOrUpdate<T>(string id, System.Linq.Expressions.Expression<System.Func<T, Task>> job, System.Func<string> cron);
                }

                public abstract class Reconciliation<TItem>
                {
                    protected async Task<int> RunAsync()
                    {
                        var applied = 0;
                        IReadOnlyList<TItem> page;
                        do
                        {
                            page = await FetchPageAsync();
                            applied += await ApplyPageAsync(page);
                        }
                        while (page.Count > 0);

                        return applied;
                    }

                    protected abstract Task<IReadOnlyList<TItem>> FetchPageAsync();

                    protected abstract Task<int> ApplyPageAsync(IReadOnlyList<TItem> items);
                }
            }
            """;
        const string app = """
            global using System;
            global using System.Collections.Generic;
            global using System.Threading.Tasks;
            global using Platform;

            namespace Fixture
            {
                using System.Linq;
                using Common.Lib;
                using Microsoft.EntityFrameworkCore;

                public sealed class Contact
                {
                    public string UserId { get; private set; } = "";

                    public static Contact Create(string userId) => new() { UserId = userId };
                }

                public interface IContactsDb
                {
                    DbSet<Contact> Contacts { get; }
                }

                public sealed class ContactsJob(IContactsDb db, IQueryable<Contact> stale) : Reconciliation<string>
                {
                    public async Task ReconcileAsync()
                    {
                        await RunAsync();
                        await stale.ExecuteDeleteAsync();
                    }

                    protected override Task<IReadOnlyList<string>> FetchPageAsync() => Task.FromResult<IReadOnlyList<string>>([]);

                    protected override Task<int> ApplyPageAsync(IReadOnlyList<string> items)
                    {
                        foreach (var userId in items)
                        {
                            db.Contacts.Add(Contact.Create(userId));
                        }

                        return Task.FromResult(items.Count);
                    }
                }

                public static class Jobs
                {
                    public static void Register(IRecurringBackgroundJobs jobs) =>
                        jobs.AddOrUpdate<ContactsJob>("contacts", job => job.ReconcileAsync(), () => "0 0 * * *");
                }
            }
            """;

        var (cards, _) = Fixture.Trace([("Orm", Orm), ("Common.Lib", platform), ("App", app)]);

        var lines = Fixture.Lines(Fixture.CardOf(cards, "ContactsJob.ReconcileAsync")).Select(l => l.Split(" when ")[0].Split(" = ")[0]);
        Assert.Equal(["Inserts Contact", "Writes Contact.UserId", "BulkSql ExecuteDeleteAsync", "Deletes Contact"], lines);
    }

    [Fact]
    public void Trace_AddToACollectionOfDependents_InsertsARowOfTheElement()
    {
        var lines = LinesOf(Shop, "private static void Handle(Store store, Product product) => store.Add(product);");

        Assert.Equal(["Mutates _products.Add", "Inserts Product"], lines);
    }

    [Fact]
    public void Trace_RemoveFromACollectionOfDependents_DeletesTheElementAndWhatGoesWithIt()
    {
        var lines = LinesOf(Shop, "private static void Handle(Store store, Product product) => store.Remove(product);");

        Assert.Equal(["Mutates _products.Remove", "Deletes Product", "Deletes Image"], lines);
    }

    [Theory]
    [InlineData("_lines.RemoveAll(line => line.Price == 0)", "Deletes Line")]
    [InlineData("_lines.Remove(_lines[0])", "Deletes Line")]
    [InlineData("_lines.RemoveAt(0)", "Deletes Line")]
    [InlineData("_lines.RemoveRange(0, 1)", "Deletes Line")]
    [InlineData("_lines.Clear()", "Deletes Line")]
    [InlineData("_marks.RemoveWhere(mark => mark.Price == 0)", "Deletes Line")]
    [InlineData("_marks.ExceptWith([])", "Deletes Line")]
    [InlineData("_marks.IntersectWith([])", "Deletes Line")]
    [InlineData("_lines.InsertRange(0, [])", "Inserts Line")]
    [InlineData("_marks.UnionWith([])", "Inserts Line")]
    public void Trace_ChangeOfAMappedChildCollection_IsAChangeOfItsRows(string statement, string change)
    {
        var model = $$"""
            namespace Fixture.Domain
            {
                public sealed class Line
                {
                    public Guid OrderId { get; private set; }

                    public int Price { get; private set; }
                }

                public sealed class Order
                {
                    private readonly List<Line> _lines = [];
                    private readonly HashSet<Line> _marks = [];

                    public IReadOnlyCollection<Line> Lines => _lines.AsReadOnly();

                    public void Change() => {{statement}};
                }
            }

            namespace Fixture.Persistence
            {
                using Fixture.Domain;
                using Microsoft.EntityFrameworkCore;
                using Microsoft.EntityFrameworkCore.Metadata.Builders;

                public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
                {
                    public void Configure(EntityTypeBuilder<Order> builder)
                    {
                        builder.HasMany(order => order.Lines)
                            .WithOne()
                            .HasForeignKey(line => line.OrderId)
                            .OnDelete(DeleteBehavior.Cascade);
                    }
                }
            }

            """;

        var lines = LinesOf(model, "private static void Handle(Order order) => order.Change();");

        Assert.Equal([$"Mutates {statement[..statement.IndexOf('(', StringComparison.Ordinal)]}", change], lines);
    }

    /// <summary>An order with lines and a note, built by factories that hand out a result.</summary>
    private static string Orders(string change) => $$"""
        namespace Fixture.Domain
        {
            public sealed class Error;

            public sealed class Outcome<T>(T? value)
            {
                public T? Value => value;

                public static implicit operator Outcome<T>(T value) => new(value);

                public static implicit operator Outcome<T>(Error error) => new(default(T));
            }

            public static class Outcomes
            {
                public static Outcome<T> Tap<T>(this Outcome<T> outcome, System.Action<T> act)
                {
                    act(outcome.Value!);
                    return outcome;
                }
            }

            public sealed class Line
            {
                public Guid OrderId { get; private set; }
            }

            public sealed class Note
            {
                public Guid OrderId { get; private set; }
            }

            public sealed class Order
            {
                private readonly List<Line> _lines = [];

                public IReadOnlyCollection<Line> Lines => _lines;

                public Note? Note { get; private set; }

                public static Outcome<Order> Open(int count)
                {
                    if (count < 0)
                    {
                        return new Error();
                    }

                    var order = new Order();
                    return order;
                }

                public static Outcome<Order> OpenAndTidy() => Open(1).Tap(order => order.Change(false));

                public static Outcome<Order> OpenUnlessThere(Order? existing)
                {
                    if (existing is not null)
                    {
                        return existing;
                    }

                    return Open(1);
                }

                public static Order Same(Order order) => order;

                public void Change(bool flag)
                {
                    {{change}}
                }
            }

            public static class Helper
            {
                public static void Change(Order target) => target.Change(true);
            }
        }

        namespace Fixture.Persistence
        {
            using Fixture.Domain;
            using Microsoft.EntityFrameworkCore;
            using Microsoft.EntityFrameworkCore.Metadata.Builders;

            public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
            {
                public void Configure(EntityTypeBuilder<Order> builder)
                {
                    builder.HasMany(order => order.Lines).WithOne().HasForeignKey(line => line.OrderId).OnDelete(DeleteBehavior.Cascade);
                    builder.HasOne(order => order.Note).WithOne().HasForeignKey<Note>(note => note.OrderId);
                }
            }
        }

        """;

    [Theory]
    [InlineData("var order = Order.Open(1).Value!; order.Change(true);", false)]
    [InlineData("var created = Order.Open(1); var order = created.Value!; order.Change(true);", false)]
    [InlineData("var order = Order.Open(1).Value!; Helper.Change(order);", false)]
    [InlineData("_ = Order.Open(1).Tap(order => order.Change(true));", false)]
    [InlineData("var order = Order.OpenAndTidy().Value!; order.Change(true);", false)]
    [InlineData("var order = Order.Same(existing); order.Change(true);", true)]
    [InlineData("var order = Order.OpenUnlessThere(existing).Value!; order.Change(true);", true)]
    [InlineData("Helper.Change(existing);", true)]
    public void Trace_ChangeOfAnObjectAFactoryHandsOut_DeletesNothing(string statements, bool deletes)
    {
        var lines = LinesOf(Orders("_lines.Clear();"), $"private static void Handle(Order existing) {{ {statements} }}");

        Assert.Equal(deletes, lines.Any(line => line.StartsWith("Deletes Line", StringComparison.Ordinal)));
    }

    [Theory]
    [InlineData("if (Note is null) { Note = new Note(); }", false)]
    [InlineData("if (Note == null) Note = new Note();", false)]
    [InlineData("if (this.Note is null && flag) this.Note = new Note();", false)]
    [InlineData("if (Note is not null) { return; } Note = new Note();", false)]
    [InlineData("if (Note is { }) { } else { Note = new Note(); }", false)]
    [InlineData("Note ??= new Note();", false)]
    [InlineData("if (Note is not null) { Note = new Note(); }", true)]
    [InlineData("if (Note is null || flag) Note = new Note();", true)]
    public void Trace_AssignmentOfADependentWhereNoneIs_ReplacesNothing(string change, bool deletes)
    {
        var lines = LinesOf(Orders(change), "private static void Handle(Order order, bool flag) => order.Change(flag);");

        Assert.Contains(lines, line => line.StartsWith("Inserts Note", StringComparison.Ordinal));
        Assert.Equal(deletes, lines.Any(line => line.StartsWith("Deletes Note", StringComparison.Ordinal)));
    }

    [Fact]
    public void Trace_DbSetRemove_DeletesWhatGoesWithTheRowButNotWhatRestrictsIt()
    {
        var lines = LinesOf(Shop, "private static void Handle(DbSet<Product> products, Product product) => products.Remove(product);");

        Assert.Equal(["Deletes Product", "Deletes Image"], lines);
    }

    [Fact]
    public void Trace_ReferenceToThePrincipal_WritesNoRowOfIt()
    {
        var lines = LinesOf(
            Shop.Replace("public Store? Store { get; set; }", "public Store? Store { get; private set; }\n public void Join(Store store) => Store = store;", StringComparison.Ordinal),
            "private static void Handle(Product product, Store store) => product.Join(store);");

        Assert.Equal(["Writes Product.Store"], lines);
    }

    [Fact]
    public void Trace_OneToOneDependent_IsInsertedAndDeletedWithTheAssignmentOfItsNavigation()
    {
        const string model = """
            namespace Fixture.Domain
            {
                public sealed class Note
                {
                }

                public sealed class Booking
                {
                    public Note? Note { get; private set; }

                    public void Forget() => Note = null;
                }
            }

            namespace Fixture.Persistence
            {
                using Fixture.Domain;
                using Microsoft.EntityFrameworkCore;
                using Microsoft.EntityFrameworkCore.Metadata.Builders;

                public sealed class BookingConfiguration : IEntityTypeConfiguration<Booking>
                {
                    public void Configure(EntityTypeBuilder<Booking> builder) => builder.HasOne(b => b.Note).WithOne().HasForeignKey<Note>(n => n);
                }
            }
            """;

        var lines = LinesOf(model, "private static void Handle(Booking booking) => booking.Forget();");

        Assert.Equal(["Deletes Note"], lines);
    }

    [Fact]
    public void Trace_ChangeOfAValueTheMappingConvertsIntoOneColumn_IsAWriteOfTheMemberThatHoldsIt()
    {
        const string model = """
            namespace Fixture.Domain
            {
                using System.Linq;

                public sealed record Line(int Left);

                public sealed class Wallet
                {
                    private List<Line> _lines = [];

                    public IReadOnlyList<Line> Lines => _lines;

                    public void Spend() => _lines = _lines.Select(l => l with { Left = l.Left - 1 }).ToList();
                }
            }

            namespace Fixture.Persistence
            {
                using Fixture.Domain;
                using Microsoft.EntityFrameworkCore;
                using Microsoft.EntityFrameworkCore.Metadata.Builders;

                public sealed class WalletConfiguration : IEntityTypeConfiguration<Wallet>
                {
                    public void Configure(EntityTypeBuilder<Wallet> builder) =>
                        builder.Property(w => w.Lines).HasColumnType("jsonb").HasConversion(lines => string.Join(',', lines), json => new List<Line>());
                }
            }
            """;

        var lines = LinesOf(model, "private static void Handle(Wallet wallet) => wallet.Spend();");

        Assert.Equal(["Writes Wallet.Lines"], lines);
    }

    [Fact]
    public void Trace_ConvertedTypeOfTheFrameworkOrABaseType_MakesNoOtherObjectOfItAStoredValue()
    {
        const string model = """
            namespace Fixture.Messaging
            {
                public sealed class Letter
                {
                    public Dictionary<string, string> Headers { get; } = [];
                }
            }

            namespace Fixture.Domain
            {
                public abstract class Envelope
                {
                    public int Attempts { get; set; }
                }

                public sealed class Notice : Envelope
                {
                }

                public sealed class Sent
                {
                    public Dictionary<string, string> Answers { get; private set; } = [];

                    public Envelope? Payload { get; private set; }
                }
            }

            namespace Fixture.Persistence
            {
                using Fixture.Domain;
                using Microsoft.EntityFrameworkCore;
                using Microsoft.EntityFrameworkCore.Metadata.Builders;

                public sealed class SentConfiguration : IEntityTypeConfiguration<Sent>
                {
                    public void Configure(EntityTypeBuilder<Sent> builder)
                    {
                        builder.Property(s => s.Answers).HasConversion(answers => "", text => new Dictionary<string, string>());
                        builder.Property(s => s.Payload).HasConversion(payload => "", text => (Envelope?)null);
                    }
                }
            }
            """;

        var lines = LinesOf(
            model,
            """private static void Handle(Fixture.Messaging.Letter letter, Notice notice) { letter.Headers.Add("a", "b"); notice.Attempts = 1; }""");

        Assert.Equal(["Writes Envelope.Attempts = Int32.1"], lines);
    }

    [Fact]
    public void Trace_AddToAListOfValuesThatNothingStores_IsNoWrite()
    {
        const string model = """
            namespace Fixture.Messaging
            {
                public sealed record LineId(int Number);

                public sealed class Request
                {
                    public List<LineId> Lines { get; } = [];
                }
            }

            namespace Fixture.Domain
            {
                using Fixture.Messaging;

                public sealed class Order
                {
                    public LineId? First { get; private set; }

                    public List<LineId> Lines { get; } = [];
                }
            }

            namespace Fixture.Persistence
            {
                using Fixture.Domain;
                using Fixture.Messaging;
                using Microsoft.EntityFrameworkCore;
                using Microsoft.EntityFrameworkCore.Metadata.Builders;

                public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
                {
                    public void Configure(EntityTypeBuilder<Order> builder) =>
                        builder.Property(o => o.First).HasConversion(id => 0, number => (LineId?)null);
                }
            }
            """;

        var lines = LinesOf(
            model,
            """private static void Handle(Order order, Fixture.Messaging.Request request, Dictionary<int, List<Fixture.Messaging.LineId>> perOrder) { order.Lines.Add(new(1)); request.Lines.Add(new(2)); perOrder[0].Add(new(3)); }""");

        Assert.Equal(["Writes Order.Lines"], lines);
    }

    [Fact]
    public void Trace_ConstructorOfARow_IsWalked()
    {
        const string model = """
            namespace Fixture.Domain
            {
                using Microsoft.EntityFrameworkCore;

                public sealed class Line
                {
                    public Line(int quantity) => Quantity = quantity;

                    public int Quantity { get; private set; }
                }

                public abstract class Context
                {
                    public abstract DbSet<Line> Lines { get; }
                }
            }
            """;

        var lines = LinesOf(model, "private static void Handle(Context db) => db.Lines.Add(new Line(2));");

        Assert.Equal(["Inserts Line", "Writes Line.Quantity = Int32.2"], lines.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Trace_AssignmentOfABackingField_IsAWriteOfItsProperty()
    {
        const string model = """
            namespace Fixture.Domain
            {
                public sealed class Balance
                {
                    private IReadOnlyList<int> _entries = [];

                    public IReadOnlyList<int> Entries => _entries;

                    public void Replace(List<int> entries) => _entries = entries;
                }
            }
            """;

        var lines = LinesOf(model, "private static void Handle(Balance balance) => balance.Replace([]);");

        Assert.Equal(["Writes Balance.Entries"], lines);
    }

    [Theory]
    [InlineData("Attempts++", "Writes Removal.Attempts")]
    [InlineData("++Attempts", "Writes Removal.Attempts")]
    [InlineData("Attempts--", "Writes Removal.Attempts")]
    [InlineData("--Attempts", "Writes Removal.Attempts")]
    [InlineData("Attempts += 2", "Writes Removal.Attempts")]
    [InlineData("(Attempts, _) = (1, 2)", "Writes Removal.Attempts = Int32.1")]
    public void Trace_WriteThatIsNotAPlainAssignment_IsAWrite(string statement, string line)
    {
        var model = $$"""
            namespace Fixture.Domain
            {
                public sealed class Removal
                {
                    public int Attempts { get; private set; }

                    public void Fail() { {{statement}}; }
                }
            }
            """;

        var lines = LinesOf(model, "private static void Handle(Removal removal) => removal.Fail();");

        Assert.Equal([line], lines);
    }

    [Theory]
    [InlineData("job!.Finish()")]
    [InlineData("job?.Finish()")]
    public void Trace_MethodOfAPlatformBaseOfARow_IsWalkedAndItsWritesAreNamedAfterTheRow(string call)
    {
        const string platform = """
            namespace Common.Lib
            {
                public enum State { Queued, Done }

                public abstract class JobRow
                {
                    public State State { get; protected set; }

                    public void Finish() => State = State.Done;
                }
            }
            """;
        // The prelude goes into the first project, so the second one names its usings itself.
        var app = $$"""
            global using System;
            global using System.Collections.Generic;
            global using System.Threading.Tasks;
            global using Platform;

            {{Orm}}
            namespace Fixture
            {
                using Common.Lib;
                using Microsoft.EntityFrameworkCore;

                public sealed class ImportJob : JobRow
                {
                }

                public abstract class Context
                {
                    public abstract DbSet<ImportJob> Jobs { get; }
                }

                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/finish", Handle);

                    private static void Handle(ImportJob? job) => {{call}};
                }
            }
            """;

        var (cards, _) = Fixture.Trace([("Common.Lib", platform), ("App", app)]);

        Assert.Equal(["Writes ImportJob.State = State.Done"], Fixture.Lines(Fixture.CardOf(cards, "Endpoint.Handle")));
    }

    /// <summary>One table for a base row and the rows derived from it, with a base class that is mapped nowhere.</summary>
    private const string Accounts = """
        namespace Fixture.Domain
        {
            public abstract class Tracked
            {
                public int Version { get; set; }
            }

            public sealed class Limit
            {
                public int Amount { get; set; }
            }

            public abstract class Entry
            {
                public Guid AccountId { get; private set; }
            }

            public sealed class Fee : Entry;

            public abstract class Account : Tracked
            {
                private readonly List<Entry> _entries = [];

                public string Name { get; protected set; } = "";

                public Limit? Limit { get; protected set; }

                public Entry? Last { get; private set; }

                public IReadOnlyList<Entry> Entries => _entries;

                public void Rename(string name) => Name = name;

                public void Raise(int amount) => Limit!.Amount = amount;

                public void Charge(Fee fee) => _entries.Add(fee);

                public void ChargeFirst(Fee fee) => _entries.Insert(0, fee);

                public void Refund(Fee fee) => _entries.Remove(fee);

                public void Forget() => _entries.Clear();

                public void Close(Fee fee) => Last ??= fee;
            }

            public sealed class CardAccount : Account
            {
                public string Number { get; private set; } = "";

                public static CardAccount Open(string name) => new() { Name = name, Number = name };
            }

            public sealed class BankAccount : Account;
        }

        namespace Fixture.Persistence
        {
            using Fixture.Domain;
            using Microsoft.EntityFrameworkCore;
            using Microsoft.EntityFrameworkCore.Metadata.Builders;

            public sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
            {
                public void Configure(EntityTypeBuilder<Account> builder)
                {
                    builder.OwnsOne(a => a.Limit);
                    builder.HasMany(a => a.Entries).WithOne().HasForeignKey(e => e.AccountId);
                }
            }
        }
        """;

    // The base type names the table, not the row: what is stored is a row of the type the code hands over.
    [Theory]
    [InlineData("DbSet<Account> rows, CardAccount card", "rows.Add(card);", "Inserts CardAccount")]
    [InlineData("DbSet<Account> rows, Account account", "rows.Add(account);", "Inserts Account")]
    [InlineData("DbSet<Account> rows, List<CardAccount> cards", "rows.AddRange(cards);", "Inserts CardAccount")]
    [InlineData("DbSet<Account> rows, CardAccount card, BankAccount bank", "rows.AddRange(card, bank);", "Inserts CardAccount", "Inserts BankAccount")]
    [InlineData("DbSet<Account> rows, CardAccount card", "rows.Remove(card);", "Deletes CardAccount", "Deletes Entry")]
    [InlineData("DbSet<Account> rows, CardAccount[] cards", "rows.RemoveRange(cards);", "Deletes CardAccount", "Deletes Entry")]
    [InlineData("DbSet<Account> rows, Account account", "rows.Remove(account);", "Deletes Account", "Deletes Entry")]
    public void Trace_DerivedRowGivenToTheSetOfItsBase_IsNamedByItsOwnType(string parameters, string statement, params string[] changes)
    {
        var lines = LinesOf(Accounts, $"private static void Handle({parameters}) {{ {statement} }}");

        Assert.Equal(changes, lines);
    }

    [Fact]
    public void Trace_GenericMethodThatStoresARow_NamesTheRowOfTheCall()
    {
        var lines = LinesOf(Accounts, """
            private static void Handle(DbSet<Account> rows, CardAccount card) => Store(rows, card);

            private static void Store<T>(DbSet<Account> rows, T row) where T : Account => rows.Add(row);
            """);

        Assert.Equal(["Inserts CardAccount"], lines);
    }

    [Theory]
    [InlineData("CardAccount account", """account.Rename("x");""", "Writes CardAccount.Name")]
    [InlineData("Account account", """account.Rename("x");""", "Writes Account.Name")]
    [InlineData("CardAccount account", "account.Raise(1);", "Writes CardAccount.Limit")]
    [InlineData("Account account", "account.Raise(1);", "Writes Account.Limit")]
    [InlineData("CardAccount account", "account.Limit!.Amount = 1;", "Writes CardAccount.Limit")]
    // A base class that is no row keeps its own name: every row of the module shares its members.
    [InlineData("CardAccount account", "account.Version++;", "Writes Tracked.Version")]
    public void Trace_InheritedMemberOfADerivedRow_IsAWriteOfTheRowItWorksOn(string parameter, string statement, string write)
    {
        var lines = LinesOf(Accounts, $"private static void Handle({parameter}) {{ {statement} }}");

        Assert.Equal([write], lines.Select(line => line.Split(" = ")[0]));
    }

    [Fact]
    public void Trace_DerivedRowBuiltByItsFactory_IsAWriteOfItsOwnType()
    {
        var lines = LinesOf(Accounts, """private static void Handle() => CardAccount.Open("x");""");

        Assert.Equal(["Writes CardAccount.Name", "Writes CardAccount.Number"], lines.Select(line => line.Split(" = ")[0]));
    }

    [Theory]
    [InlineData("account.Charge(fee);", "Inserts Fee")]
    [InlineData("account.ChargeFirst(fee);", "Inserts Fee")]
    [InlineData("account.Refund(fee);", "Deletes Fee")]
    [InlineData("account.Close(fee);", "Inserts Fee")]
    [InlineData("account.Forget();", "Deletes Entry")]
    public void Trace_DerivedDependent_IsNamedByItsOwnTypeWhereTheCodeSaysIt(string statement, string change)
    {
        var lines = LinesOf(Accounts, $"private static void Handle(CardAccount account, Fee fee) {{ {statement} }}");

        Assert.Equal([change], lines.Where(line => !line.StartsWith("Mutates", StringComparison.Ordinal)).Select(line => line.Split(" when ")[0]));
    }
}
