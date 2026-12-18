using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using Common.Application.Persistence.Inbox;
using Common.Domain.Entities;
using Common.InterModuleRequests.Contracts;
using Common.Tests.OpenApi;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.SignalR;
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
                    // The endpoint is named only once it has answered, so a request that the code sends while it answers is told
                    // apart from one that a test sends as its act by the endpoint being under way.
                    using (log.EnterRequest())
                    {
                        await pipeline(context);
                    }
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
        if (context.GetEndpoint() is not RouteEndpoint { RoutePattern.RawText: { } template } endpoint || HubTransport.Carries(endpoint))
        {
            return;
        }

        var path = OpenApiResponseValidator.DocumentPath(template, context.GetRouteValue("version") as string);
        var status = context.Response.StatusCode;
        log.NoteRequest(
            $"{context.Request.Method} {path}", status, status >= 400 ? ErrorKeyOf(capture) : null, HandlerOf(endpoint));
    }

    /// <summary>
    ///     The method the endpoint runs, named as a behavior card names it once the type parameters are dropped, null for a
    ///     route mapped without one.
    /// </summary>
    private static string? HandlerOf(Endpoint endpoint)
    {
        if (endpoint.Metadata.GetMetadata<MethodInfo>() is not { DeclaringType: { } declaring } method)
        {
            return null;
        }

        // The full name of a constructed generic type spells out its arguments, that of its definition only counts them.
        var type = declaring.IsGenericType ? declaring.GetGenericTypeDefinition() : declaring;
        return $"{Regex.Replace(type.FullName!, "`[0-9]+", string.Empty).Replace('+', '.')}.{method.Name}";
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
        services.AddSingleton<HubLifecycle>();
        services.AddSingleton(OutboundCallList.OfRepository);
        services.Configure<HubOptions>(options => options.AddFilter<ScenarioHubFilter>());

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
    ///     Puts the recorder around every type on an effect path list (<see cref="OutboundCallList" />): the interfaces whose
    ///     calls leave the system, the bus that events are put on, the request client and the factories that build such
    ///     objects. Call it once every registration of the host is made, a derived factory's included, because a
    ///     registration added or replaced later is not wrapped.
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
        services.GetService<ScenarioLog>()?.NoteEntry(EntryNames.Consume(handler));
    }

    /// <summary>
    ///     Calls an inter-module request handler that the container builds and names it as the entry point of the open
    ///     act, in one step, so the name is always the handler that was called. The handler runs in a scope of its own,
    ///     with the bus out of the way, as <c>ConsumerHarness</c> runs a consumer. A handler built by hand cannot be an act.
    /// </summary>
    public static async Task<TResponse> RequestHandlerAsync<THandler, TRequest, TResponse>(IServiceProvider root, TRequest request)
        where THandler : class, IInterModuleRequestHandler<TRequest, TResponse>
        where TRequest : class, IInterModuleRequest<TResponse>
        where TResponse : class
    {
        using var entered = Enter(root, EntryNames.Handle(typeof(THandler)));
        await using var scope = root.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<THandler>().HandleAsync(request, CancellationToken.None);
    }

    /// <summary>
    ///     Runs one method of a sweep service that the container builds and names it as the entry point of the open act,
    ///     in one step. The method is read from the call, as a recurring job registration names it, so a sweep that has no
    ///     shared interface still gets a name that cannot be misspelled or differ from the call. A sweep built by hand
    ///     cannot be an act.
    /// </summary>
    public static async Task SweepAsync<TService>(IServiceProvider root, Expression<Func<TService, Task>> run)
        where TService : class
    {
        if (run.Body is not MethodCallExpression { Object: ParameterExpression } call)
        {
            throw new ArgumentException("A sweep run is one call of a method of the service, such as s => s.SweepAsync().", nameof(run));
        }

        using var entered = Enter(root, EntryNames.Sweep(typeof(TService), call.Method.Name));
        await using var scope = root.CreateAsyncScope();
        await run.Compile()(scope.ServiceProvider.GetRequiredService<TService>());
    }

    /// <summary>
    ///     Names the entry point for as long as the caller runs it. Nothing happens while no act is open or the host has no
    ///     recorder, so a call that only arranges a test is not a scenario.
    /// </summary>
    private static IDisposable? Enter(IServiceProvider services, string entry)
    {
        return services.GetService<ScenarioLog>()?.EnterEntry(entry);
    }

    /// <summary>
    ///     The service behind the recorder's stand-in. A test that needs the fake it registered (to queue an answer or read
    ///     what it was sent) takes it from here, because the container hands out the stand-in for a listed interface.
    ///     A service that is not a stand-in comes back as it is.
    /// </summary>
    public static T Unwrap<T>(T service) where T : class
    {
        return service is IStandIn standIn ? (T)standIn.Target : service;
    }
}
