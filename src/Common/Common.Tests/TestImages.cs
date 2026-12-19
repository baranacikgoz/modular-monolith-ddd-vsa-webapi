namespace Common.Tests;

/// <summary>
///     The container images the tests start. A product runs here the version docker-compose.yml runs on a developer's
///     machine; <c>SourceRuleTests</c> holds the two together.
/// </summary>
public static class TestImages
{
    public const string Postgres = "postgres:17-alpine";
    public const string Redis = "redis:7.4";
    public const string RabbitMq = "rabbitmq:3.13-management-alpine";
    public const string Keycloak = "quay.io/keycloak/keycloak:26.7";
    public const string LocalStack = "localstack/localstack:4.10";
}
