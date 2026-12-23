using System.Globalization;
using Common.Application.Options;
using Microsoft.Extensions.Configuration;

namespace Notifications.Infrastructure;

/// <summary>Which text of a message is the one of the default culture, for the senders and for the startup check alike.</summary>
internal static class DefaultCultureTemplate
{
    /// <summary>The key of a template: the language alone, so <c>tr-TR</c> and <c>tr</c> read the same text.</summary>
    public static string LanguageOf(string defaultCulture) => new CultureInfo(defaultCulture).TwoLetterISOLanguageName;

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

        var language = LanguageOf(defaultCulture);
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
