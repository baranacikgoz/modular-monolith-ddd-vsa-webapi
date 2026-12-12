using System.Net;
using System.Net.Http.Json;
using Common.Application.Auth;
using Common.Domain.StronglyTypedIds;
using IAM.Application.Persistence;
using IAM.Domain.ApiKeys;
using IAM.Infrastructure.Auth.ApiKey;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Products.Application.Persistence;
using Xunit;

namespace Host.Tests;

/// <summary>A key's writes on another module's route are recorded under the key's own id.</summary>
public class ApiKeyAuditTests(ApiKeyAuditTests.RealAuthHostTestFactory factory)
    : IClassFixture<ApiKeyAuditTests.RealAuthHostTestFactory>
{
    public sealed class RealAuthHostTestFactory : HostTestFactory
    {
        protected override bool UseTestAuthentication => false;
    }

    [Fact]
    public async Task WriteWithAKey_IsRecordedUnderTheKeyId()
    {
        var secret = ApiKeySecret.Generate();
        var apiKey = ApiKey.Create(
            "audit-test", secret.Hash, secret.Hint, [KeycloakScopes.ProductTemplates.Create], expiresAt: null);
        using var scope = factory.Services.CreateScope();
        var iam = scope.ServiceProvider.GetRequiredService<IIamDbContext>();
        iam.ApiKeys.Add(apiKey);
        await iam.SaveChangesAsync();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Api-Key", secret.Value);
        var model = Guid.NewGuid().ToString("N");

        using var response = await client.PostAsJsonAsync(
            new Uri("/v1/product-templates", UriKind.Relative),
            new { brand = "Acme", model, color = "red" });

        Assert.True(response.StatusCode == HttpStatusCode.OK,
            $"Status: {response.StatusCode}. Body: {await response.Content.ReadAsStringAsync()}");
        var products = scope.ServiceProvider.GetRequiredService<IProductsDbContext>();
        // The products seeder writes templates of its own in the background.
        var createdBy = await products.ProductTemplates
            .AsNoTracking()
            .Where(t => t.Model == model)
            .Select(t => t.CreatedBy)
            .SingleAsync();
        Assert.Equal(new ApplicationUserId(apiKey.Id.Value), createdBy);
    }
}
