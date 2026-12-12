using System.Text.Json;
using System.Text.Json.Serialization;

namespace IAM.Infrastructure.Keycloak.Representations;

internal sealed class ClientRepresentation
{
    [JsonPropertyName("id")] public string? Id { get; set; }
    [JsonPropertyName("clientId")] public string ClientId { get; set; } = string.Empty;
    [JsonPropertyName("name")] public string? Name { get; set; }
    [JsonPropertyName("enabled")] public bool Enabled { get; set; }
    [JsonPropertyName("attributes")] public Dictionary<string, string>? Attributes { get; set; }
    [JsonPropertyName("protocolMappers")] public List<ProtocolMapperRepresentation>? ProtocolMappers { get; set; }

    /// <summary>Every field not named above, so that writing a client back keeps it.</summary>
    [JsonExtensionData] public Dictionary<string, JsonElement>? Other { get; set; }
}

internal sealed class ProtocolMapperRepresentation
{
    [JsonPropertyName("id")] public string? Id { get; set; }
    [JsonPropertyName("name")] public string Name { get; set; } = string.Empty;
    [JsonPropertyName("protocol")] public string Protocol { get; set; } = "openid-connect";
    [JsonPropertyName("protocolMapper")] public string ProtocolMapper { get; set; } = string.Empty;
    [JsonPropertyName("config")] public Dictionary<string, string> Config { get; set; } = [];
}

internal sealed class ClientRoleRepresentation
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("name")] public string Name { get; set; } = string.Empty;
    [JsonPropertyName("description")] public string? Description { get; set; }
    [JsonPropertyName("attributes")] public Dictionary<string, List<string>>? Attributes { get; set; }
}

internal sealed class ServiceAccountRepresentation
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
}

internal sealed class EventRepresentation
{
    /// <summary>Unix milliseconds.</summary>
    [JsonPropertyName("time")] public long Time { get; set; }
}
