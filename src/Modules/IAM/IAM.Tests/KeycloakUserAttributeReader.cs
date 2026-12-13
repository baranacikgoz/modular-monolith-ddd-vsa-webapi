using System.Net.Http.Headers;
using System.Net.Http.Json;
using Common.Application.Options;
using Common.Domain.StronglyTypedIds;
using IAM.Application.Keycloak;
using IAM.Infrastructure.Keycloak;
using IAM.Infrastructure.Keycloak.Representations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace IAM.Tests;

/// <summary>Reads a custom attribute straight from Keycloak's Admin REST API, for attributes <see cref="KeycloakUser" /> does not expose.</summary>
internal static class KeycloakUserAttributeReader
{
    internal static async Task<string?> ReadAsync(
        IntegrationTestWebAppFactory factory, IServiceProvider services, ApplicationUserId userId, string attribute)
    {
        var tokenProvider = services.GetRequiredService<IServiceAccountTokenProvider>();
        var realm = services.GetRequiredService<IOptions<KeycloakOptions>>().Value.Realm;

        using var http = new HttpClient { BaseAddress = new Uri(factory.KeycloakBaseAddress + "/") };
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer", await tokenProvider.GetAccessTokenAsync(false, CancellationToken.None));

        var user = await http.GetFromJsonAsync<UserRepresentation>(
            new Uri(KeycloakPaths.Admin(realm, $"users/{userId}"), UriKind.Relative));

        return user?.Attributes?.GetValueOrDefault(attribute)?.FirstOrDefault();
    }

    /// <summary>The names of the realm roles mapped to the user, read straight from Keycloak's Admin REST API.</summary>
    internal static async Task<IReadOnlyList<string>> RealmRolesAsync(
        IntegrationTestWebAppFactory factory, IServiceProvider services, ApplicationUserId userId)
    {
        var tokenProvider = services.GetRequiredService<IServiceAccountTokenProvider>();
        var realm = services.GetRequiredService<IOptions<KeycloakOptions>>().Value.Realm;

        using var http = new HttpClient { BaseAddress = new Uri(factory.KeycloakBaseAddress + "/") };
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer", await tokenProvider.GetAccessTokenAsync(false, CancellationToken.None));

        var roles = await http.GetFromJsonAsync<List<RoleName>>(
            new Uri(KeycloakPaths.Admin(realm, $"users/{userId}/role-mappings/realm"), UriKind.Relative));

        return roles?.Select(role => role.Name).ToList() ?? [];
    }

    private sealed record RoleName(string Name);

    internal static Task<string?> PhoneNumberVerifiedAsync(
        IntegrationTestWebAppFactory factory, IServiceProvider services, ApplicationUserId userId)
    {
        return ReadAsync(factory, services, userId, UserAttributes.PhoneNumberVerified);
    }

    /// <summary>The user's <c>emailVerified</c> flag, read straight from Keycloak's Admin REST API.</summary>
    internal static async Task<bool?> EmailVerifiedAsync(
        IntegrationTestWebAppFactory factory, IServiceProvider services, ApplicationUserId userId)
    {
        var tokenProvider = services.GetRequiredService<IServiceAccountTokenProvider>();
        var realm = services.GetRequiredService<IOptions<KeycloakOptions>>().Value.Realm;

        using var http = new HttpClient { BaseAddress = new Uri(factory.KeycloakBaseAddress + "/") };
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer", await tokenProvider.GetAccessTokenAsync(false, CancellationToken.None));

        var user = await http.GetFromJsonAsync<UserRepresentation>(
            new Uri(KeycloakPaths.Admin(realm, $"users/{userId}"), UriKind.Relative));

        return user?.EmailVerified;
    }
}
