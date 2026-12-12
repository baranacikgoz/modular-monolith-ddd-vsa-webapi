using System.Globalization;
using Common.Application.Localization.Resources;
using Common.Application.Validation;
using FluentValidation;
using IAM.Domain.ApiKeys;

namespace IAM.Endpoints.ApiKeys.v1.Create;

public sealed record Request
{
    public required string Name { get; init; }
    public required IReadOnlyList<string> Scopes { get; init; }

    /// <summary>A key without an expiry lives until it is revoked.</summary>
    public DateTimeOffset? ExpiresAt { get; init; }
}

public sealed class RequestValidator : CustomValidator<Request>
{
    public RequestValidator(IResxLocalizer localizer, TimeProvider timeProvider)
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(localizer.ApiKeys_Create_Name_NotEmpty)
            .MaximumLength(ApiKeyConstants.NameMaxLength)
            .WithMessage(string.Format(CultureInfo.CurrentCulture, localizer.ApiKeys_Create_Name_MaxLength,
                ApiKeyConstants.NameMaxLength));

        RuleFor(x => x.Scopes)
            .NotEmpty()
            .WithMessage(localizer.ApiKeys_Create_Scopes_NotEmpty);

        RuleFor(x => x.ExpiresAt)
            .Must(expiresAt => expiresAt is null || expiresAt > timeProvider.GetUtcNow())
            .WithMessage(localizer.ApiKeys_Create_ExpiresAt_InTheFuture);
    }
}
