using Common.Application.Localization.Resources;
using Common.Application.ModelBinders;
using Common.Application.Validation;
using FluentValidation;
using IAM.Domain.ApiKeys;
using Microsoft.AspNetCore.Mvc;

namespace IAM.Endpoints.ApiKeys.v1.Revoke;

public sealed record Request
{
    [FromRoute]
    [ModelBinder<StronglyTypedIdBinder<ApiKeyId>>]
    public required ApiKeyId Id { get; init; }
}

public sealed class RequestValidator : CustomValidator<Request>
{
    public RequestValidator(IResxLocalizer localizer)
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(localizer.ApiKeys_Revoke_Id_NotEmpty);
    }
}
