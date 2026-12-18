using System.Collections.Concurrent;
using Common.Application.Options;
using Host.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Serilog.Extensions.Logging;
using RequestLoggingOptions = Serilog.AspNetCore.RequestLoggingOptions;

namespace Host.Tests;

/// <summary>
///     A host whose log entries a test can read. The logger is built from the host's own settings and enrichers, and both
///     the application's loggers and the request log write through it.
/// </summary>
internal sealed class LogCapturingHostFactory : HostTestFactory
{
    private readonly CollectingSink _sink = new();

    public IReadOnlyCollection<LogEvent> Entries => _sink.Entries;

    public static string? Property(LogEvent entry, string name)
    {
        return entry.Properties.TryGetValue(name, out var property) && property is ScalarValue scalar
            ? scalar.Value?.ToString()
            : null;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton(sp => new LoggerConfiguration()
                .ApplyConfigurations(sp.GetRequiredService<IOptions<ObservabilityOptions>>().Value,
                    sp.GetRequiredService<IHostEnvironment>())
                .WriteTo.Sink(_sink)
                .CreateLogger());
            services.AddSingleton<ILoggerFactory>(sp => new SerilogLoggerFactory(sp.GetRequiredService<Logger>()));
            services.AddOptions<RequestLoggingOptions>()
                .Configure<Logger>((options, logger) => options.Logger = logger);
        });
    }

    private sealed class CollectingSink : ILogEventSink
    {
        public ConcurrentQueue<LogEvent> Entries { get; } = new();

        public void Emit(LogEvent logEvent)
        {
            Entries.Enqueue(logEvent);
        }
    }
}
