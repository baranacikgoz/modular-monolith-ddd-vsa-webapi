using Common.Application.Auth;
using Serilog.Context;

namespace Host.Middlewares;

internal class EnrichLogsWithUserInfoMiddleware(ICurrentUser currentUser) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var userId = string.IsNullOrEmpty(currentUser.IdAsString) ? "Anonymous" : currentUser.IdAsString;

        using (LogContext.PushProperty("User", userId))
        using (LogContext.PushProperty("SessionId", currentUser.SessionId))
        using (LogContext.PushProperty("ApiKey", context.User.ApiKeyId()))
        {
            await next(context);
        }
    }
}
