using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using Common.Application.Auth;
using Common.Domain.ResultMonad;
using Common.Domain.StronglyTypedIds;
using IAM.Application.Keycloak;
using IAM.Domain.ApiKeys;
using IAM.Domain.Errors;
using IAM.Infrastructure.Auth.ApiKeys;
using IAM.Infrastructure.Keycloak.Representations;
using Microsoft.Extensions.Logging;

namespace IAM.Infrastructure.Keycloak;

/// <summary>
///     API keys. Only clients whose id starts with <see cref="ApiKeyClients.ClientIdPrefix" /> are ever read or written
///     here. Every change to a key drops this instance's cached token for it.
/// </summary>
internal sealed partial class KeycloakAdminClient : IKeycloakApiKeyStore
{
    private const string ClientsResource = "clients";
    private const string ScopeModeAttribute = "apikey.mode";
    private const string CreatedByAttribute = "apikey.createdBy";
    private const string CreatedAtAttribute = "apikey.createdAt";
    private const string ActsForMapperName = "api key acts for";
    private const string ExpiryMapperName = "api key expiry";
    private const string ServiceAccountLastName = "API";
    private const int ClientPageSize = 100;

    public async Task<IReadOnlyList<ApiKeyScope>> ListScopesAsync(CancellationToken cancellationToken)
    {
        var resourceClient = await ResourceClientUuidAsync(cancellationToken);
        var roles = await KeyRolesAsync(resourceClient, cancellationToken);

        return roles
            .Select(role => new ApiKeyScope(role.Name, ModeOf(role)!.Value, role.Description ?? string.Empty))
            .OrderBy(scope => scope.Name, StringComparer.Ordinal)
            .ToList();
    }

    public async Task<KeycloakApiKeyPage> ListAsync(int skip, int take, CancellationToken cancellationToken)
    {
        var clients = await ReadEveryPageAsync<ClientRepresentation>(
            $"{ClientsResource}?clientId={ApiKeyClients.ClientIdPrefix}&search=true", ClientPageSize, cancellationToken);

        // Keycloak's search is a substring match and has no order by creation.
        var keys = clients
            .Where(c => c.ClientId.StartsWith(ApiKeyClients.ClientIdPrefix, StringComparison.Ordinal))
            .OrderByDescending(CreatedAt)
            .ThenBy(c => c.ClientId, StringComparer.Ordinal)
            .ToList();

        var page = keys.Skip(skip).Take(take).ToList();
        var result = new KeycloakApiKey[page.Count];
        if (page.Count > 0)
        {
            var resourceClient = await ResourceClientUuidAsync(cancellationToken);
            var parallelism = new ParallelOptions
            {
                MaxDegreeOfParallelism = keycloakOptionsProvider.Value.UserLookupConcurrency,
                CancellationToken = cancellationToken
            };
            await Parallel.ForAsync(0, page.Count, parallelism, async (index, ct) =>
                result[index] = await ToApiKeyAsync(page[index], resourceClient, ct));
        }

        return new KeycloakApiKeyPage(result, keys.Count);
    }

    public async Task<Result<KeycloakApiKey>> GetAsync(string keyId, CancellationToken cancellationToken)
    {
        var client = await FindClientAsync(keyId, cancellationToken);
        if (client is null)
        {
            return Error.NotFound(nameof(KeycloakApiKey), keyId);
        }

        var resourceClient = await ResourceClientUuidAsync(cancellationToken);
        return await ToApiKeyAsync(client, resourceClient, cancellationToken);
    }

    public async Task<CreatedKeycloakApiKey> CreateAsync(NewKeycloakApiKey key, CancellationToken cancellationToken)
    {
        var options = keycloakOptionsProvider.Value;
        var resourceClient = await ResourceClientUuidAsync(cancellationToken);
        var roles = await RolesNamedAsync(resourceClient, key.Scopes, cancellationToken);
        var keyId = ApiKeyFormat.NewId();

        var mappers = new List<ProtocolMapperRepresentation>
        {
            // Without it a key that holds no scope would miss the audience and be refused as unauthenticated.
            new()
            {
                Name = "api key audience",
                ProtocolMapper = "oidc-audience-mapper",
                Config = new Dictionary<string, string>
                {
                    ["included.client.audience"] = options.ResourceClientId,
                    ["access.token.claim"] = "true"
                }
            }
        };
        if (key.ActsForUserId is { } actsFor)
        {
            mappers.Add(ClaimMapper(ActsForMapperName, JwtClaimNames.ApiKeyActsFor, actsFor.ToString()));
        }

        if (key.ExpiresAt is { } expiresAt)
        {
            mappers.Add(ExpiryMapper(expiresAt));
        }

        var client = new ClientRepresentation
        {
            // Chosen here and not by Keycloak: a client whose creation was not answered can only be deleted by its id.
            Id = DefaultIdType.CreateVersion7().ToString(),
            ClientId = ApiKeyClients.ClientIdPrefix + keyId,
            Name = key.Name,
            Enabled = true,
            Attributes = new Dictionary<string, string>
            {
                [CreatedByAttribute] = key.CreatedBy.ToString(),
                [CreatedAtAttribute] = timeProvider.GetUtcNow().ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture)
            },
            ProtocolMappers = mappers,
            Other = ClientCredentialsOnly()
        };
        try
        {
            // A caller that leaves does not cut it off: Keycloak could finish it after the delete below found nothing.
            await WriteAsync(HttpMethod.Post, ClientsResource, client, CancellationToken.None);
            var serviceAccount = await ServiceAccountAsync(client.Id, cancellationToken);
            await NameServiceAccountAsync(serviceAccount, keyId, key.Name, cancellationToken);
            await ChangeRolesAsync(HttpMethod.Post, serviceAccount, resourceClient, roles, cancellationToken);
            var secret = await ReadAsync<CredentialRepresentation>(
                $"{ClientsResource}/{client.Id}/client-secret", cancellationToken);

            return new CreatedKeycloakApiKey(keyId, ApiKeyFormat.Compose(options.ApiKeyPrefix, keyId, secret.Value));
        }
        catch
        {
            await DeleteHalfMadeKeyAsync(client.Id, keyId);
            throw;
        }
    }

    public async Task<Result> UpdateAsync(string keyId, UpdateKeycloakApiKey update, CancellationToken cancellationToken)
    {
        var client = await FindClientAsync(keyId, cancellationToken);
        if (client is null)
        {
            return Error.NotFound(nameof(KeycloakApiKey), keyId);
        }

        if (!client.Enabled)
        {
            return ApiKeyErrors.ApiKeyRevoked;
        }

        var resourceClient = await ResourceClientUuidAsync(cancellationToken);
        var serviceAccount = await ServiceAccountAsync(client.Id!, cancellationToken);
        var held = await HeldRolesAsync(serviceAccount, resourceClient, cancellationToken);
        var wanted = await RolesNamedAsync(resourceClient, update.Scopes, cancellationToken);

        // Removals first: a failure half way through must leave the key with less, never with more.
        var removed = held.Where(h => wanted.All(w => w.Name != h.Name)).ToList();
        await ChangeRolesAsync(HttpMethod.Delete, serviceAccount, resourceClient, removed, cancellationToken);
        await SetExpiryAsync(client, update.ExpiresAt, cancellationToken);
        var added = wanted.Where(w => held.All(h => h.Name != w.Name)).ToList();
        await ChangeRolesAsync(HttpMethod.Post, serviceAccount, resourceClient, added, cancellationToken);

        client.Name = update.Name;
        client.ProtocolMappers = null;
        await WriteAsync(HttpMethod.Put, $"{ClientsResource}/{client.Id}", client, cancellationToken);
        await NameServiceAccountAsync(serviceAccount, keyId, update.Name, cancellationToken);

        apiKeyTokens.Forget(keyId);
        return Result.Success;
    }

    public async Task<Result<string>> RotateSecretAsync(string keyId, CancellationToken cancellationToken)
    {
        var client = await FindClientAsync(keyId, cancellationToken);
        if (client is null)
        {
            return Error.NotFound(nameof(KeycloakApiKey), keyId);
        }

        if (!client.Enabled)
        {
            return ApiKeyErrors.ApiKeyRevoked;
        }

        using var response = await SendAsync(
            () => new HttpRequestMessage(HttpMethod.Post, AdminUri($"{ClientsResource}/{client.Id}/client-secret")),
            cancellationToken);
        response.EnsureSuccessStatusCode();
        var secret = await response.Content.ReadFromJsonAsync<CredentialRepresentation>(cancellationToken)
                     ?? throw new HttpRequestException("Keycloak returned no client secret.");

        apiKeyTokens.Forget(keyId);
        return ApiKeyFormat.Compose(keycloakOptionsProvider.Value.ApiKeyPrefix, keyId, secret.Value);
    }

    public async Task<Result> RevokeAsync(string keyId, CancellationToken cancellationToken)
    {
        var client = await FindClientAsync(keyId, cancellationToken);
        if (client is null)
        {
            return Error.NotFound(nameof(KeycloakApiKey), keyId);
        }

        if (client.Enabled)
        {
            client.Enabled = false;
            client.ProtocolMappers = null;
            await WriteAsync(HttpMethod.Put, $"{ClientsResource}/{client.Id}", client, cancellationToken);
        }

        apiKeyTokens.Forget(keyId);
        return Result.Success;
    }

    private static Dictionary<string, System.Text.Json.JsonElement> ClientCredentialsOnly() =>
        System.Text.Json.JsonSerializer.SerializeToElement(new
            {
                protocol = "openid-connect",
                publicClient = false,
                serviceAccountsEnabled = true,
                standardFlowEnabled = false,
                implicitFlowEnabled = false,
                directAccessGrantsEnabled = false,
                // The decision policies read the key's client roles from its token.
                fullScopeAllowed = true
            })
            .EnumerateObject()
            .ToDictionary(p => p.Name, p => p.Value);

    private static ProtocolMapperRepresentation ClaimMapper(string name, string claim, string value) =>
        new()
        {
            Name = name,
            ProtocolMapper = "oidc-hardcoded-claim-mapper",
            Config = new Dictionary<string, string>
            {
                ["claim.name"] = claim,
                ["claim.value"] = value,
                ["jsonType.label"] = "String",
                ["access.token.claim"] = "true",
                ["id.token.claim"] = "false",
                ["userinfo.token.claim"] = "false"
            }
        };

    private static ProtocolMapperRepresentation ExpiryMapper(DateTimeOffset expiresAt) =>
        ClaimMapper(ExpiryMapperName, JwtClaimNames.ApiKeyExpiresAt,
            expiresAt.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture));

    private static ApiKeyMode? ModeOf(ClientRoleRepresentation role) =>
        Enum.TryParse<ApiKeyMode>(role.Attributes?.GetValueOrDefault(ScopeModeAttribute)?.FirstOrDefault(),
            ignoreCase: true, out var mode)
            ? mode
            : null;

    private static DateTimeOffset CreatedAt(ClientRepresentation client) =>
        long.TryParse(client.Attributes?.GetValueOrDefault(CreatedAtAttribute), NumberStyles.Integer,
            CultureInfo.InvariantCulture, out var seconds)
            ? DateTimeOffset.FromUnixTimeSeconds(seconds)
            : DateTimeOffset.UnixEpoch;

    private static DateTimeOffset? ExpiresAt(ClientRepresentation client)
    {
        var value = client.ProtocolMappers?.FirstOrDefault(m => m.Name == ExpiryMapperName)?.Config
            .GetValueOrDefault("claim.value");
        return long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var seconds)
            ? DateTimeOffset.FromUnixTimeSeconds(seconds)
            : null;
    }

    private static ApplicationUserId? UserId(string? value) =>
        DefaultIdType.TryParse(value, out var id) ? new ApplicationUserId(id) : null;

    private async Task<KeycloakApiKey> ToApiKeyAsync(
        ClientRepresentation client, string resourceClient, CancellationToken cancellationToken)
    {
        var serviceAccount = await ServiceAccountAsync(client.Id!, cancellationToken);
        var roles = await HeldRolesAsync(serviceAccount, resourceClient, cancellationToken);
        var events = await ReadAsync<List<EventRepresentation>>(
            $"events?type=CLIENT_LOGIN&client={Uri.EscapeDataString(client.ClientId)}&max=1", cancellationToken);

        return new KeycloakApiKey(
            client.ClientId[ApiKeyClients.ClientIdPrefix.Length..],
            client.Name ?? string.Empty,
            !client.Enabled,
            UserId(client.ProtocolMappers?.FirstOrDefault(m => m.Name == ActsForMapperName)?.Config
                .GetValueOrDefault("claim.value")),
            ExpiresAt(client),
            CreatedAt(client),
            UserId(client.Attributes?.GetValueOrDefault(CreatedByAttribute)) ?? default,
            roles.Select(r => r.Name).Order(StringComparer.Ordinal).ToList(),
            events.Count > 0 ? DateTimeOffset.FromUnixTimeMilliseconds(events[0].Time) : null);
    }

    private async Task<ClientRepresentation?> FindClientAsync(string keyId, CancellationToken cancellationToken)
    {
        if (!ApiKeyFormat.IsId(keyId))
        {
            return null;
        }

        var found = await ReadAsync<List<ClientRepresentation>>(
            $"{ClientsResource}?clientId={ApiKeyClients.ClientIdPrefix}{keyId}", cancellationToken);
        return found.FirstOrDefault();
    }

    private async Task<string> ResourceClientUuidAsync(CancellationToken cancellationToken)
    {
        var clientId = keycloakOptionsProvider.Value.ResourceClientId;
        var found = await ReadAsync<List<ClientRepresentation>>(
            $"{ClientsResource}?clientId={Uri.EscapeDataString(clientId)}", cancellationToken);
        // Keycloak answered: the realm or the setting is wrong, which is no outage.
        return found.FirstOrDefault()?.Id ?? throw new InvalidOperationException($"Keycloak has no client '{clientId}'.");
    }

    private async Task<List<ClientRoleRepresentation>> KeyRolesAsync(
        string resourceClient, CancellationToken cancellationToken)
    {
        var roles = await ReadAsync<List<ClientRoleRepresentation>>(
            $"{ClientsResource}/{resourceClient}/roles?briefRepresentation=false", cancellationToken);
        return roles.Where(role => ModeOf(role) is not null).ToList();
    }

    private async Task<List<ClientRoleRepresentation>> RolesNamedAsync(
        string resourceClient, IReadOnlyCollection<string> names, CancellationToken cancellationToken)
    {
        var roles = await KeyRolesAsync(resourceClient, cancellationToken);
        return roles.Where(role => names.Contains(role.Name, StringComparer.Ordinal)).ToList();
    }

    private async Task<string> ServiceAccountAsync(string clientUuid, CancellationToken cancellationToken)
    {
        var user = await ReadAsync<ServiceAccountRepresentation>(
            $"{ClientsResource}/{clientUuid}/service-account-user", cancellationToken);
        return user.Id;
    }

    private Task<List<ClientRoleRepresentation>> HeldRolesAsync(
        string serviceAccount, string resourceClient, CancellationToken cancellationToken) =>
        ReadAsync<List<ClientRoleRepresentation>>(
            $"{UsersResource}/{serviceAccount}/role-mappings/clients/{resourceClient}", cancellationToken);

    private Task ChangeRolesAsync(HttpMethod method, string serviceAccount, string resourceClient,
        List<ClientRoleRepresentation> roles, CancellationToken cancellationToken) =>
        roles.Count == 0
            ? Task.CompletedTask
            : WriteAsync(method, $"{UsersResource}/{serviceAccount}/role-mappings/clients/{resourceClient}", roles,
                cancellationToken);

    private async Task SetExpiryAsync(
        ClientRepresentation client, DateTimeOffset? expiresAt, CancellationToken cancellationToken)
    {
        var current = client.ProtocolMappers?.FirstOrDefault(m => m.Name == ExpiryMapperName);
        var mappers = $"{ClientsResource}/{client.Id}/protocol-mappers/models";

        if (expiresAt is null)
        {
            if (current is not null)
            {
                await WriteAsync(HttpMethod.Delete, $"{mappers}/{current.Id}", body: null, cancellationToken);
            }

            return;
        }

        var mapper = ExpiryMapper(expiresAt.Value);
        if (current is null)
        {
            await WriteAsync(HttpMethod.Post, mappers, mapper, cancellationToken);
            return;
        }

        mapper.Id = current.Id;
        await WriteAsync(HttpMethod.Put, $"{mappers}/{current.Id}", mapper, cancellationToken);
    }

    /// <summary>
    ///     The service account's name is what a user lookup shows for what the key wrote. The realm's user profile refuses
    ///     most punctuation in names, so only the harmless part of the key's name is kept.
    /// </summary>
    private async Task NameServiceAccountAsync(
        string serviceAccount, string keyId, string name, CancellationToken cancellationToken)
    {
        var shown = new string(name.Where(c => char.IsLetterOrDigit(c) || c is ' ' or '-' or '_' or '.').ToArray()).Trim();
        var named = await UpdateUserAsync(
            UserId(serviceAccount) ?? throw new HttpRequestException("Keycloak returned a non-UUID service account id."),
            new UpdateKeycloakUser(shown.Length > 0 ? shown : keyId, ServiceAccountLastName),
            cancellationToken);
        if (named.IsFailure)
        {
            throw new HttpRequestException(
                $"Keycloak refused the service account's name: {named.Error!.Key}.", inner: null, named.Error.StatusCode);
        }
    }

    /// <summary>
    ///     A half-made key would be listed and could not be used. A caller that has left does not stop the delete, and a
    ///     delete that fails does not hide why the key was not made.
    /// </summary>
    private async Task DeleteHalfMadeKeyAsync(string clientUuid, string keyId)
    {
        try
        {
            using var response = await SendAsync(
                () => new HttpRequestMessage(HttpMethod.Delete, AdminUri($"{ClientsResource}/{clientUuid}")),
                CancellationToken.None);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                LogHalfMadeKeyNotFound(logger, keyId);
                return;
            }

            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex) when (KeycloakFailure.IsFailedCall(ex, CancellationToken.None))
        {
            LogHalfMadeKeyLeft(logger, keyId, ex);
        }
    }

    private async Task<T> ReadAsync<T>(string path, CancellationToken cancellationToken)
    {
        using var response = await SendAsync(
            () => new HttpRequestMessage(HttpMethod.Get, AdminUri(path)), cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(cancellationToken)
               ?? throw new HttpRequestException($"Keycloak returned an empty response for '{path}'.");
    }

    private async Task WriteAsync(HttpMethod method, string path, object? body, CancellationToken cancellationToken)
    {
        using var response = await SendAsync(
            () => new HttpRequestMessage(method, AdminUri(path))
            {
                Content = body is null ? null : JsonContent.Create(body)
            },
            cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    [LoggerMessage(Level = LogLevel.Warning,
        Message = "API key {KeyId} could not be made and Keycloak has no trace of it; if it finishes the creation late, the half-made key is listed until it is revoked.")]
    private static partial void LogHalfMadeKeyNotFound(ILogger logger, string keyId);

    [LoggerMessage(Level = LogLevel.Error,
        Message = "API key {KeyId} could not be made and the compensating delete also failed; a half-made key may be listed until it is revoked.")]
    private static partial void LogHalfMadeKeyLeft(ILogger logger, string keyId, Exception ex);
}
