using Common.Application.Validation;
using FluentValidation;

namespace Common.Application.Options;

/// <summary>The minimum age of self-service registration, 0 sets no limit.</summary>
public class RegistrationOptions
{
    /// <summary>The youngest age, in whole years, at which a person may register. Zero sets no limit.</summary>
    public required int? MinimumAgeYears { get; set; }
}

public class RegistrationOptionsValidator : CustomValidator<RegistrationOptions>
{
    private const int OldestSettableAge = 120;

    public RegistrationOptionsValidator()
    {
        RuleFor(o => o.MinimumAgeYears)
            .NotNull()
            .InclusiveBetween(0, OldestSettableAge);
    }
}
