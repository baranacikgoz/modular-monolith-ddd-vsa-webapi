using System.Net;
using System.Reflection;
using System.Text.Json;
using Common.Infrastructure.Resiliency;
using Common.Tests.Helpers;
using IAM.Application.Keycloak;
using IAM.Domain.Errors;
using IAM.Infrastructure.Keycloak;
using Xunit;

namespace IAM.Tests.Keycloak;

/// <summary>What the clients that let an outage of Keycloak out as an exception throw, and what they leave as it is.</summary>
public sealed class OutageReportingTests
{
    public static TheoryData<string, string> CallsOfEveryClient()
    {
        var calls = new TheoryData<string, string>();
        foreach (var client in new[] { typeof(IKeycloakAdminClient), typeof(IKeycloakApiKeyStore), typeof(IKeycloakPermissionClient) })
        {
            foreach (var method in client.GetMethods())
            {
                calls.Add(client.Name, method.Name);
            }
        }

        return calls;
    }

    [Theory]
    [MemberData(nameof(CallsOfEveryClient))]
    public async Task Call_KeycloakDoesNotAnswer_ReportsTheOutage(string client, string method)
    {
        var failure = PipelineRejections.Named(nameof(Polly.Timeout.TimeoutRejectedException));

        var outage = await Assert.ThrowsAsync<DependencyOutageException>(() => CallAsync(client, method, failure));

        Assert.Same(IdentityErrors.IdentityProviderUnavailable, outage.Answer);
        Assert.Same(failure, outage.InnerException);
    }

    [Theory]
    [MemberData(nameof(PipelineRejections.Names), MemberType = typeof(PipelineRejections))]
    public async Task ThePipelineGivesUp_IsAnOutage(string thrown)
    {
        await Assert.ThrowsAsync<DependencyOutageException>(() => FailWithAsync(PipelineRejections.Named(thrown)));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    [InlineData(HttpStatusCode.RequestTimeout)]
    [InlineData(HttpStatusCode.TooManyRequests)]
    public async Task ALostConnectionOrAServerThatCannotAnswerNow_IsAnOutageThatKeepsTheStatus(HttpStatusCode? status)
    {
        var outage = await Assert.ThrowsAsync<DependencyOutageException>(() =>
            FailWithAsync(new HttpRequestException("failed", inner: null, status)));

        Assert.Equal(status, outage.StatusCode);
    }

    [Fact]
    public async Task AnAnswerThatCannotBeRead_IsAnOutage()
    {
        var unreadable = new JsonException("'<' is an invalid start of a value.");

        var outage = await Assert.ThrowsAsync<DependencyOutageException>(() => FailWithAsync(unreadable));

        Assert.Same(unreadable, outage.InnerException);
    }

    // Keycloak is up and refused the call: consumers read the status, and nobody is told to try again later.
    [Theory]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.Forbidden)]
    public async Task ARefusal_IsNotAnOutage(HttpStatusCode status)
    {
        var refusal = new HttpRequestException("refused", inner: null, status);

        Assert.Same(refusal, await Assert.ThrowsAsync<HttpRequestException>(() => FailWithAsync(refusal)));
    }

    [Fact]
    public async Task TheCallerCancels_IsNotAnOutage()
    {
        using var caller = new CancellationTokenSource();
        await caller.CancelAsync();

        await Assert.ThrowsAsync<TaskCanceledException>(() =>
            KeycloakOutage.ReportAsync(() => Task.FromException(new TaskCanceledException("cancelled")), caller.Token));
    }

    private static Task FailWithAsync(Exception failure) =>
        KeycloakOutage.ReportAsync(() => Task.FromException(failure), TestContext.Current.CancellationToken);

    private static Task CallAsync(string client, string method, Exception failure)
    {
        object reporting = client switch
        {
            nameof(IKeycloakAdminClient) => new OutageReportingKeycloakAdminClient(Failing.Client<IKeycloakAdminClient>(failure)),
            nameof(IKeycloakApiKeyStore) => new OutageReportingKeycloakApiKeyStore(Failing.Client<IKeycloakApiKeyStore>(failure)),
            nameof(IKeycloakPermissionClient) => new OutageReportingKeycloakPermissionClient(Failing.Client<IKeycloakPermissionClient>(failure)),
            _ => throw new ArgumentOutOfRangeException(nameof(client), client, "Unknown client.")
        };
        var called = reporting.GetType().GetMethod(method)!;
        var arguments = called.GetParameters()
            .Select(parameter => parameter.ParameterType.IsValueType ? Activator.CreateInstance(parameter.ParameterType) : null)
            .ToArray();

        return (Task)called.Invoke(reporting, arguments)!;
    }

    /// <summary>A client whose every call throws.</summary>
    internal class Failing : DispatchProxy
    {
        private Exception? _failure;

        public static T Client<T>(Exception failure)
            where T : class
        {
            var client = Create<T, Failing>();
            ((Failing)(object)client)._failure = failure;
            return client;
        }

        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) => throw _failure!;
    }
}
