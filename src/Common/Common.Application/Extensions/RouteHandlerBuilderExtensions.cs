using Common.Application.EndpointFilters;
using Common.Domain.ResultMonad;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;

namespace Common.Application.Extensions;

// A handler returns Result or Result<T>, and the transformer turns it into the HTTP response. The transformer
// therefore declares that response itself: minimal APIs would otherwise document the handler's return type, the
// Result wrapper, as the body of a 200.
public static class RouteHandlerBuilderExtensions
{
    public static RouteHandlerBuilder TransformResultToNoContentResponse(this RouteHandlerBuilder builder)
    {
        return builder
            .RemoveResultResponseMetadata()
            .Produces(StatusCodes.Status204NoContent)
            .AddEndpointFilter<ResultToResponseTransformer>();
    }

    public static RouteHandlerBuilder TransformResultTo<T>(this RouteHandlerBuilder builder)
    {
        return builder
            .RemoveResultResponseMetadata()
            .Produces<T>()
            .AddEndpointFilter<ResultToResponseTransformer<T>>();
    }

    public static RouteHandlerBuilder TransformResultToCreatedResponse<T>(this RouteHandlerBuilder builder)
    {
        return builder
            .RemoveResultResponseMetadata()
            .Produces<T>(StatusCodes.Status201Created)
            .AddEndpointFilter<ResultToCreatedResponseTransformer<T>>();
    }

    public static RouteHandlerBuilder TransformResultToAcceptedResponse<T>(this RouteHandlerBuilder builder)
    {
        return builder
            .RemoveResultResponseMetadata()
            .Produces<T>(StatusCodes.Status202Accepted)
            .AddEndpointFilter<ResultToAcceptedResponseTransformer<T>>();
    }

    /// <summary>
    ///     For a handler that answers with the file itself (an ASP.NET result, passed through untouched) and with a
    ///     failed <c>Result&lt;T&gt;</c> otherwise. The success response is the file, of <paramref name="contentType" />.
    /// </summary>
    public static RouteHandlerBuilder TransformResultToFileResponse<T>(this RouteHandlerBuilder builder, string contentType)
    {
        return builder
            .RemoveResultResponseMetadata()
            .Produces<string>(StatusCodes.Status200OK, contentType)
            .AddEndpointFilter<ResultToResponseTransformer<T>>();
    }

    private static RouteHandlerBuilder RemoveResultResponseMetadata(this RouteHandlerBuilder builder)
    {
        builder.Add(endpoint =>
        {
            for (var index = endpoint.Metadata.Count - 1; index >= 0; index--)
            {
                if (endpoint.Metadata[index] is IProducesResponseTypeMetadata { Type: { } type } && IsResult(type))
                {
                    endpoint.Metadata.RemoveAt(index);
                }
            }
        });

        return builder;
    }

    private static bool IsResult(Type type)
    {
        return type == typeof(Result) || (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Result<>));
    }
}
