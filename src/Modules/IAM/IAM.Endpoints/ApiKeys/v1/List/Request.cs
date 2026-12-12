using Common.Application.Localization.Resources;
using Common.Application.Pagination;

namespace IAM.Endpoints.ApiKeys.v1.List;

public sealed record Request : PaginationRequest;

public sealed class RequestValidator(IResxLocalizer localizer) : PaginationRequestValidator<Request>(localizer);
