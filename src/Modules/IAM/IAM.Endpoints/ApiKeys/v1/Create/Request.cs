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

    /// <summary>The user the key acts for. Without one the key is a platform caller of its own.</summary>
    public Guid? ActsForUserId { get; init; }

    public DateTimeOffset? ExpiresAt { get; init; }
}

public sealed class RequestValidator : CustomValidator<Request>
{
    public RequestValidator(IResxLocalizer localizer, TimeProvider timeProvider)
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(localizer.ApiKeys_Name_NotEmpty)
            .MaximumLength(ApiKeyConstants.NameMaxLength)
            .WithMessage(string.Format(CultureInfo.CurrentCulture, localizer.ApiKeys_Name_MaximumLength,
                ApiKeyConstants.NameMaxLength));

        RuleFor(x => x.Scopes)
            .NotEmpty()
            .WithMessage(localizer.ApiKeys_Scopes_NotEmpty);

        RuleFor(x => x.ExpiresAt)
            .Must(expiresAt => expiresAt > timeProvider.GetUtcNow())
            .WithMessage(localizer.ApiKeys_ExpiresAt_InFuture)
            .When(x => x.ExpiresAt is not null);
    }
}
