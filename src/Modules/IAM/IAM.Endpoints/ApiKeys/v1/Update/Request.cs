using System.Globalization;
using Common.Application.Localization.Resources;
using Common.Application.Validation;
using FluentValidation;
using IAM.Domain.ApiKeys;
using IAM.Infrastructure.Auth.ApiKeys;
using Microsoft.AspNetCore.Mvc;

namespace IAM.Endpoints.ApiKeys.v1.Update;

public sealed record Request
{
    [FromRoute] public required string Id { get; init; }

    [FromBody] public required RequestBody Body { get; init; }

    /// <summary>The whole new state: a null expiry means the key never expires.</summary>
    public sealed record RequestBody
    {
        public required string Name { get; init; }
        public required IReadOnlyList<string> Scopes { get; init; }
        public DateTimeOffset? ExpiresAt { get; init; }
    }
}

public sealed class RequestValidator : CustomValidator<Request>
{
    public RequestValidator(IResxLocalizer localizer, TimeProvider timeProvider)
    {
        RuleFor(x => x.Id)
            .Must(ApiKeyFormat.IsId)
            .WithMessage(localizer.ApiKeys_Id_Invalid);

        RuleFor(x => x.Body.Name)
            .NotEmpty()
            .WithMessage(localizer.ApiKeys_Name_NotEmpty)
            .MaximumLength(ApiKeyConstants.NameMaxLength)
            .WithMessage(string.Format(CultureInfo.CurrentCulture, localizer.ApiKeys_Name_MaximumLength,
                ApiKeyConstants.NameMaxLength));

        RuleFor(x => x.Body.Scopes)
            .NotEmpty()
            .WithMessage(localizer.ApiKeys_Scopes_NotEmpty);

        RuleFor(x => x.Body.ExpiresAt)
            .Must(expiresAt => expiresAt > timeProvider.GetUtcNow())
            .WithMessage(localizer.ApiKeys_ExpiresAt_InFuture)
            .When(x => x.Body.ExpiresAt is not null);
    }
}
