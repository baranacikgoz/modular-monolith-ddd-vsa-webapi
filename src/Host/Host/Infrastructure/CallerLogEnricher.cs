using Common.Application.Auth;
using Serilog.Core;
using Serilog.Events;

namespace Host.Infrastructure;

/// <summary>
///     Puts the caller of the running request on every log entry written during it. The caller is read when the entry is
///     written, so no place in the middleware pipeline is too early or too late to carry it: the request log entry and the
///     entry of an unhandled exception are written outside everything that follows authentication.
/// </summary>
internal sealed class CallerLogEnricher(IHttpContextAccessor httpContextAccessor) : ILogEventEnricher
{
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var context = httpContextAccessor.HttpContext;
        if (context?.RequestServices?.GetService<ICurrentUser>() is not { } caller)
        {
            return;
        }

        var userId = string.IsNullOrEmpty(caller.IdAsString) ? "Anonymous" : caller.IdAsString;

        logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("User", userId));
        logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("SessionId", caller.SessionId));
        logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("ApiKey", context.User.ApiKeyId()));
    }
}
