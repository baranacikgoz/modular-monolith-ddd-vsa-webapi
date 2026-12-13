using System.Globalization;
using Common.Application.Localization.Resources;
using Common.Application.Options;
using FluentValidation;

namespace IAM.Endpoints.Common.Validations;

public static partial class CommonValidations
{
    public static IRuleBuilderOptions<T, string> BirthDateValidation<T>(
        this IRuleBuilderInitial<T, string> ruleBuilder,
        IResxLocalizer localizer,
        RegistrationOptions registration,
        TimeProvider timeProvider)
    {
        var minimumAge = registration.MinimumAgeYears!.Value;

        return ruleBuilder
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(localizer.Register_BirthDate_NotEmpty)
            .Must(str => TryParse(str, out _))
            .WithMessage(string.Format(
                CultureInfo.CurrentCulture, localizer.Register_BirthDate_Format, Domain.Constants.TurkishDateFormat))
            .Must(str => minimumAge == 0
                         || (TryParse(str, out var birthDate)
                             && birthDate <= DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime).AddYears(-minimumAge)))
            .WithMessage(string.Format(
                CultureInfo.CurrentCulture, localizer.Register_BirthDate_MinimumAge, minimumAge));
    }

    private static bool TryParse(string value, out DateOnly birthDate)
    {
        return DateOnly.TryParseExact(
            value, Domain.Constants.TurkishDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out birthDate);
    }
}
