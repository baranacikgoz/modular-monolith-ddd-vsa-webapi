using System.Globalization;
using Common.Application.Options;
using Microsoft.Extensions.Configuration;

namespace Notifications.Infrastructure;

internal static class DefaultCultureTemplate
{
    /// <summary>
    ///     A message is written in the default culture when nobody chose a language, or when the chosen one has no template. If even
    ///     that is missing, every send would fail at runtime; fail at boot instead. Read from configuration (not
    ///     <c>IOptions</c>) because this runs during DI registration.
    /// </summary>
    /// <param name="template">Where the texts of one message are configured, e.g. <c>SmsOptions:Templates:Otp</c>.</param>
    public static void RequireTemplateForDefaultCulture(
        this IConfiguration configuration, Func<IEnumerable<string>> configuredLanguages, string template)
    {
        var defaultCulture = configuration
            .GetSection(nameof(ResxLocalizationOptions))
            .GetValue<string>(nameof(ResxLocalizationOptions.DefaultCulture));

        // Languages are read lazily: with no default culture configured (partial test configs) there is
        // nothing to check, and the Templates section may not even be bound.
        if (defaultCulture is null)
        {
            return;
        }

        // The senders look a template up by the language alone, exactly like this.
        var language = new CultureInfo(defaultCulture).TwoLetterISOLanguageName;
        if (configuredLanguages().Contains(language, StringComparer.Ordinal))
        {
            return;
        }

        throw new InvalidOperationException(
            $"{template} has no entry '{language}' for the default culture '{defaultCulture}' " +
            $"({nameof(ResxLocalizationOptions)}:{nameof(ResxLocalizationOptions.DefaultCulture)}). " +
            "Every send falls back to that template, so it must exist.");
    }
}
