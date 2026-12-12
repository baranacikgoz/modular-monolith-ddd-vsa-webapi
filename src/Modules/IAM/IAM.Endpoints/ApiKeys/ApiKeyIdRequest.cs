using Common.Application.Localization.Resources;
using Common.Application.Validation;
using FluentValidation;
using IAM.Infrastructure.Auth.ApiKeys;
using Microsoft.AspNetCore.Mvc;

namespace IAM.Endpoints.ApiKeys;

public sealed record ApiKeyIdRequest
{
    [FromRoute] public required string Id { get; init; }
}

public sealed class ApiKeyIdRequestValidator : CustomValidator<ApiKeyIdRequest>
{
    public ApiKeyIdRequestValidator(IResxLocalizer localizer)
    {
        RuleFor(x => x.Id)
            .Must(ApiKeyFormat.IsId)
            .WithMessage(localizer.ApiKeys_Id_Invalid);
    }
}
