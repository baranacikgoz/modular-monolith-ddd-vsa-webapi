using Common.Application.Persistence;
using Common.Domain.StronglyTypedIds;
using Common.InterModuleRequests.Contracts;
using Common.InterModuleRequests.IAM;
using Common.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Products.Infrastructure.Persistence;
using Products.Infrastructure.Persistence.Seeding;
using Products.Tests.Support;
using Xunit;

namespace Products.Tests.Seeding;

public class SeederTests(IntegrationTestWebAppFactory factory) : ProductsIntegrationTest(factory)
{
    [Fact]
    public void Module_RegistersItsSeederWithTheStartupSeeding()
    {
        var seeders = Scope.ServiceProvider.GetServices<IDatabaseSeeder>();

        Assert.Single(seeders.OfType<ProductsDatabaseSeeder>());
    }

    [Fact]
    public async Task SeedDb_OnAnEmptyDatabase_CreatesSampleStoresTemplatesAndProducts()
    {
        ApplicationUserId[] owners = [new(TestIds.Next()), new(TestIds.Next())];
        var users = Substitute.For<IInterModuleRequestClient<GetSeedUserIdsRequest, GetSeedUserIdsResponse>>();
        users.SendAsync(Arg.Any<GetSeedUserIdsRequest>(), Arg.Any<CancellationToken>()).Returns(new GetSeedUserIdsResponse(owners));
        var seeder = new Seeder(users, Scope.ServiceProvider.GetRequiredService<ProductsDbContext>(), NullLogger<Seeder>.Instance);

        await seeder.SeedDbAsync(CancellationToken.None);

        var stores = await Db.Stores.AsNoTracking().ToListAsync();
        Assert.Equal(owners.Select(o => o.Value).Order(), stores.Select(s => s.OwnerId.Value).Order());
        Assert.Equal(4, await Db.ProductTemplates.CountAsync());
        var products = await Db.Products.AsNoTracking().ToListAsync();
        Assert.Equal(4, products.Count);
        Assert.All(stores, store => Assert.Equal(2, products.Count(p => p.StoreId == store.Id)));
    }
}
