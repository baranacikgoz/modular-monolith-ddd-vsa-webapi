using System.Collections.Concurrent;
using Common.Tests;
using IAM.Application.Keycloak;
using Microsoft.Extensions.DependencyInjection;
using Polly.Timeout;

namespace IAM.Tests.Keycloak;

/// <summary>
///     Which Keycloak clients of one host get no answer. The handler stands in front of the resilience pipeline and ends a
///     call the way the pipeline does when Keycloak answers too late, so no retry is waited for and no circuit opens. The
///     test classes that share a host run one after another, so no other test meets the silence.
/// </summary>
internal sealed class SilentKeycloak
{
    private readonly ConcurrentDictionary<string, byte> _silentClients = new();

    public static void AddTo(IServiceCollection services)
    {
        services.AddSingleton<SilentKeycloak>();
        foreach (var client in new[] { nameof(IKeycloakAdminClient), nameof(IKeycloakApiKeyStore), nameof(IKeycloakPermissionClient) })
        {
            services.AddHttpClient(client).ConfigureAdditionalHttpMessageHandlers((handlers, provider) =>
                handlers.Insert(0, new Handler(provider.GetRequiredService<SilentKeycloak>(), client)));
        }
    }

    /// <summary>Until the returned object is disposed, every call of <paramref name="client" /> stays without an answer.</summary>
    public static IDisposable For(IntegrationTestFactory factory, string client)
    {
        var keycloak = factory.Services.GetRequiredService<SilentKeycloak>();
        keycloak._silentClients[client] = 0;
        return new Silence(keycloak, client);
    }

    private sealed class Silence(SilentKeycloak keycloak, string client) : IDisposable
    {
        public void Dispose() => keycloak._silentClients.TryRemove(client, out _);
    }

    private sealed class Handler(SilentKeycloak keycloak, string client) : DelegatingHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            keycloak._silentClients.ContainsKey(client)
                ? Task.FromException<HttpResponseMessage>(new TimeoutRejectedException("no answer in time"))
                : base.SendAsync(request, cancellationToken);
    }
}
