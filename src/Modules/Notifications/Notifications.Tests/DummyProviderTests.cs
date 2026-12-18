#pragma warning disable CA1707 // Remove the underscores from member name

using Microsoft.Extensions.Logging;
using Notifications.Application.Email;
using Notifications.Application.Push;
using Notifications.Application.Sms;
using Notifications.Infrastructure.Email;
using Notifications.Infrastructure.Push;
using Notifications.Infrastructure.Sms;
using Notifications.Tests.Support;
using Xunit;

namespace Notifications.Tests;

/// <summary>The Dummy providers send nothing: the message goes to the log, and the caller is told it went out.</summary>
public sealed class DummyProviderTests : IDisposable
{
    private readonly LogCapture _log = new();
    private readonly ILoggerFactory _loggers;

    public DummyProviderTests()
    {
        _loggers = LoggerFactory.Create(builder => builder.AddProvider(_log));
    }

    public void Dispose()
    {
        _loggers.Dispose();
        _log.Dispose();
    }

    [Fact]
    public async Task DummySms_LogsTheMessageInsteadOfSendingIt()
    {
        var gateway = new DummySmsGateway(_loggers.CreateLogger<DummySmsGateway>());

        var result = await gateway.SendAsync(
            new SmsMessage("+905550000000", "code 123456", SmsCategory.Transactional), TestContext.Current.CancellationToken);

        Assert.False(result.IsFailure);
        var warning = Assert.Single(_log.Warnings);
        Assert.Contains("+905550000000", warning, StringComparison.Ordinal);
        Assert.Contains("code 123456", warning, StringComparison.Ordinal);
    }

    [Fact]
    public async Task DummyEmail_LogsTheMessageInsteadOfSendingIt()
    {
        var gateway = new DummyEmailGateway(_loggers.CreateLogger<DummyEmailGateway>());

        var result = await gateway.SendAsync(
            new EmailMessage("someone@example.com", "Your code", "<p>body</p>"), TestContext.Current.CancellationToken);

        Assert.False(result.IsFailure);
        var warning = Assert.Single(_log.Warnings);
        Assert.Contains("someone@example.com", warning, StringComparison.Ordinal);
        Assert.Contains("Your code", warning, StringComparison.Ordinal);
    }

    [Fact]
    public async Task DummyPush_LogsTheMessageInsteadOfSendingIt()
    {
        var gateway = new DummyPushGateway(_loggers.CreateLogger<DummyPushGateway>());

        var result = await gateway.SendAsync(
            new PushMessage(["first", "second"], "New sign-in", "body"), TestContext.Current.CancellationToken);

        Assert.False(result.IsFailure);
        var warning = Assert.Single(_log.Warnings);
        Assert.Contains("2 token(s): New sign-in", warning, StringComparison.Ordinal);
    }
}
