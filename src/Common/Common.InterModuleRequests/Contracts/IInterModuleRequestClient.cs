using Common.Domain.Outbound;

namespace Common.InterModuleRequests.Contracts;

[Outbound(OutboundKind.Requests)]
public interface IInterModuleRequestClient<TRequest, TResponse>
    where TRequest : class, IInterModuleRequest<TResponse>
    where TResponse : class
{
    Task<TResponse> SendAsync(TRequest request, CancellationToken cancellationToken);
}
