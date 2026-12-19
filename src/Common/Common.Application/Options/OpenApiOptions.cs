using Common.Application.Validation;
using FluentValidation;

namespace Common.Application.Options;

/// <summary>The Swagger switch and the API metadata.</summary>
public class OpenApiOptions
{
    public required bool EnableSwagger { get; set; }
    public required string Title { get; set; }

    public required string Description { get; set; }

    public required string ContactName { get; set; }

    public required string ContactEmail { get; set; }

    /// <summary>The name of the license the API declares. It comes with <see cref="LicenseUrl" />, or neither is set.</summary>
    public string? LicenseName { get; set; }

    public string? LicenseUrl { get; set; }
}

public class OpenApiOptionsValidator : CustomValidator<OpenApiOptions>
{
    public OpenApiOptionsValidator()
    {
        RuleFor(o => o.Title)
            .NotEmpty()
            .WithMessage("Title must not be empty.");

        RuleFor(o => o.Description)
            .NotEmpty()
            .WithMessage("Description must not be empty.");

        RuleFor(o => o.ContactName)
            .NotEmpty()
            .WithMessage("ContactName must not be empty.");

        RuleFor(o => o.ContactEmail)
            .NotEmpty()
            .WithMessage("ContactEmail must not be empty.");

        When(o => o.LicenseName is not null || o.LicenseUrl is not null, () =>
        {
            RuleFor(o => o.LicenseName)
                .NotEmpty()
                .WithMessage("LicenseName must not be empty when a license is declared.");

            RuleFor(o => o.LicenseUrl)
                .NotEmpty()
                .WithMessage("LicenseUrl must not be empty when a license is declared.")
                .Must(url => Uri.TryCreate(url, UriKind.Absolute, out _))
                .WithMessage("LicenseUrl must be a valid URL.");
        });
    }
}
