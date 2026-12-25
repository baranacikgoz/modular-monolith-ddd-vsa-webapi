using System.Net;
using Common.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Products.Tests.Support;
using Xunit;

namespace Products.Tests.Persistence;

/// <summary>
///     EF Core finds a query it has compiled by its expression, constants included. A value that changes from request to
///     request has to reach it as a parameter, otherwise each value costs a compilation.
/// </summary>
[Collection("IntegrationTestCollection")]
public class CompiledQueryTests(IntegrationTestWebAppFactory factory) : ProductsIntegrationTest(factory)
{
    [Fact]
    public async Task Get_OfAnotherProduct_UsesTheQueryThatIsAlreadyCompiled()
    {
        var seeded = await ProductsSeed.StoreWithProductsAsync(Db, DefaultUser, "First", "Second");
        await ReadAsync(seeded.Products[0].Id.ToString());
        await AssertTheLogHearsCompilationsAsync();
        CompilationLog.Clear();

        await ReadAsync(seeded.Products[1].Id.ToString());

        Assert.Empty(CompilationLog.Compiled);
    }

    /// <summary>
    ///     An empty log proves nothing when nobody writes to it. A query whose tag holds a value of its own was never compiled
    ///     before, so the log has to hold it.
    /// </summary>
    private async Task AssertTheLogHearsCompilationsAsync()
    {
        var value = TestIds.Token();

        await Db.Products.TagWith(value).AnyAsync();

        Assert.Contains(CompilationLog.Compiled, query => query.Contains(value, StringComparison.Ordinal));
    }

    private async Task ReadAsync(string productId)
    {
        using var response = await AuthorizedClient().GetAsync(new Uri($"/v1/products/{productId}", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
