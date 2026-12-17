using System.Reflection;
using System.Text.Json;
using Common.Application.Persistence.Inbox;
using Common.Domain.Entities;
using Common.Tests.OpenApi;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace Common.Tests.Scenarios;

/// <summary>
///     Reads what a save writes while an act is open: the rows (entity, state, changed properties) and the domain events,
///     which <c>OutboxSaveHelper</c> has already added to the tracker as <see cref="AuditLogEntry" /> rows by then.
/// </summary>
internal sealed class ScenarioInterceptor(ScenarioLog log) : SaveChangesInterceptor
{
    /// <summary>Set by the auditing interceptor on every row, so they say nothing about the scenario.</summary>
    private static readonly HashSet<string> _auditColumns =
        typeof(AuditableEntity).GetProperties().Select(p => p.Name).ToHashSet(StringComparer.Ordinal);

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Record(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        Record(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void Record(DbContext? context)
    {
        if (context is null || log.Current is not { } act)
        {
            return;
        }

        foreach (var entry in context.ChangeTracker.Entries())
        {
            if (entry.State is not (EntityState.Added or EntityState.Modified or EntityState.Deleted))
            {
                continue;
            }

            switch (entry.Entity)
            {
                case AuditLogEntry audit:
                    lock (act.Gate)
                    {
                        act.DomainEvents.Add($"{audit.AggregateType}:{audit.EventType}");
                    }

                    continue;
                case ProcessedMessage:
                    // The consumer inbox is platform bookkeeping, every consumer scenario would carry it.
                    continue;
            }

            var properties = Changed(entry);
            if (entry.State == EntityState.Modified && properties.Count == 0)
            {
                continue;
            }

            var row = properties.Count == 0
                ? $"{entry.Metadata.ClrType.Name} {entry.State}"
                : $"{entry.Metadata.ClrType.Name} {entry.State}: {string.Join(", ", properties)}";
            lock (act.Gate)
            {
                act.Rows.Add(row);
            }
        }
    }

    /// <summary>
    ///     The names of the changed properties. Only an enum or a bool also shows its value: it carries business meaning and
    ///     is the same on every run, where an id, a date or a text is random test data or personal data.
    /// </summary>
    private static List<string> Changed(EntityEntry entry)
    {
        var changed = new List<string>();
        foreach (var property in entry.Properties)
        {
            var name = property.Metadata.Name;
            if (_auditColumns.Contains(name))
            {
                continue;
            }

            var modified = entry.State == EntityState.Modified;
            if (modified && !property.IsModified)
            {
                continue;
            }

            var type = Nullable.GetUnderlyingType(property.Metadata.ClrType) ?? property.Metadata.ClrType;
            var valued = type.IsEnum || type == typeof(bool);
            if (valued)
            {
                changed.Add($"{name}={property.CurrentValue}");
            }
            else if (modified)
            {
                changed.Add(name);
            }
        }

        changed.Sort(StringComparer.Ordinal);
        return changed;
    }
}

/// <summary>Tells the open act which endpoint a request reached and how it answered.</summary>
internal sealed class ScenarioStartupFilter(ScenarioLog log) : IStartupFilter
{
    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
    {
        return app =>
        {
            app.Use(async (context, pipeline) =>
            {
                if (log.Current is null)
                {
                    await pipeline(context);
                    return;
                }

                var original = context.Response.Body;
                var capture = new CaptureStream(original);
                context.Response.Body = capture;

                try
                {
                    await pipeline(context);
                }
                finally
                {
                    context.Response.Body = original;
                }

                Note(context, capture);
            });

            next(app);
        };
    }

    private void Note(HttpContext context, CaptureStream capture)
    {
        if (context.GetEndpoint() is not RouteEndpoint { RoutePattern.RawText: { } template })
        {
            return;
        }

        var path = OpenApiResponseValidator.DocumentPath(template, context.GetRouteValue("version") as string);
        var status = context.Response.StatusCode;
        log.NoteRequest($"{context.Request.Method} {path}", status, status >= 400 ? ErrorKeyOf(capture) : null);
    }

    private static string? ErrorKeyOf(CaptureStream capture)
    {
        if (capture.Overflowed)
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(capture.Text);
            return document.RootElement.ValueKind == JsonValueKind.Object
                   && document.RootElement.TryGetProperty("errorKey", out var key)
                   && key.ValueKind == JsonValueKind.String
                ? key.GetString()
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}

internal static class ScenarioRecording
{
    /// <summary>
    ///     Adds the recorder to a test host: the log, the startup filter and the interceptor of every module DbContext the
    ///     host registered. Call it after the modules are registered.
    /// </summary>
    public static void Attach(IServiceCollection services, string? connectionString)
    {
        services.AddSingleton(new ScenarioLog(connectionString, ScenarioStore.Default));
        services.AddSingleton<ScenarioInterceptor>();
        services.AddSingleton<IStartupFilter, ScenarioStartupFilter>();

        var contexts = services
            .Where(d => d.ServiceType.IsGenericType && d.ServiceType.GetGenericTypeDefinition() == typeof(DbContextOptions<>))
            .Select(d => d.ServiceType.GetGenericArguments()[0])
            .Distinct()
            .ToList();

        var attach = typeof(ScenarioRecording).GetMethod(nameof(AttachTo), BindingFlags.NonPublic | BindingFlags.Static)!;
        foreach (var context in contexts)
        {
            attach.MakeGenericMethod(context).Invoke(null, [services]);
        }
    }

    /// <summary>
    ///     Puts the recorder around every interface on an effect path list (<see cref="OutboundCallList" />). Call it once
    ///     every registration of the host is made, a derived factory's included, because a registration added or replaced
    ///     later is not wrapped.
    /// </summary>
    public static void WrapOutbound(IServiceCollection services)
    {
        OutboundRecording.Wrap(services, OutboundCallList.OfRepository);
    }

    private static void AttachTo<TContext>(IServiceCollection services) where TContext : DbContext
    {
        services.ConfigureDbContext<TContext>((sp, options) => options.AddInterceptors(sp.GetRequiredService<ScenarioInterceptor>()));
    }
}

/// <summary>What a test support class outside this project needs of the recorder.</summary>
public static class ScenarioActs
{
    /// <summary>
    ///     Names the message consumer an open act is about, for a harness that delivers a message to a handler. Nothing
    ///     happens while no act is open, so a delivery that only arranges a test is not a scenario.
    /// </summary>
    public static void Consumer(IServiceProvider services, Type handler)
    {
        services.GetService<ScenarioLog>()?.NoteEntry($"consume {handler.FullName}");
    }

    /// <summary>
    ///     Names the inter-module request handler an open act is about, for a harness that calls <c>HandleAsync</c> on a
    ///     handler the container built. A handler is called with the bus out of the way in a test, so nothing but the call
    ///     can announce it. Nothing happens while no act is open.
    /// </summary>
    public static void RequestHandler(IServiceProvider services, Type handler)
    {
        services.GetService<ScenarioLog>()?.NoteEntry($"handle {handler.FullName}");
    }

    /// <summary>
    ///     Names the sweep an open act is about: the method of the service that a recurring job registration calls. A sweep
    ///     is a class without a shared interface and with its own method name, so the method is part of the entry point.
    ///     Nothing happens while no act is open.
    /// </summary>
    public static void Sweep(IServiceProvider services, Type service, string method)
    {
        services.GetService<ScenarioLog>()?.NoteEntry($"sweep {MethodOf(service, method)}");
    }

    /// <summary>
    ///     Names the hub method an open act is about, including the connection events <c>OnConnectedAsync</c> and
    ///     <c>OnDisconnectedAsync</c>. Nothing happens while no act is open.
    /// </summary>
    public static void Hub(IServiceProvider services, Type hub, string method)
    {
        services.GetService<ScenarioLog>()?.NoteEntry($"hub {MethodOf(hub, method)}");
    }

    /// <summary>
    ///     <c>Type.Method</c>, and a method the type does not have is an error at once: a misspelled name would otherwise
    ///     commit a scenario under an entry point that no card has.
    /// </summary>
    private static string MethodOf(Type type, string method)
    {
        const BindingFlags any = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        if (type.GetMethods(any).All(m => m.Name != method))
        {
            throw new ArgumentException($"{type.FullName} has no method '{method}'.", nameof(method));
        }

        return $"{type.FullName}.{method}";
    }

    /// <summary>
    ///     The service behind the recorder's stand-in. A test that needs the fake it registered (to queue an answer or read
    ///     what it was sent) takes it from here, because the container hands out the stand-in for a listed interface.
    ///     A service that is not a stand-in comes back as it is.
    /// </summary>
    public static T Unwrap<T>(T service) where T : class
    {
        return service is OutboundProxy proxy ? (T)proxy.Target : service;
    }
}
