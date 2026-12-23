using System.Text.RegularExpressions;

namespace Notifications.Infrastructure.Alerts;

/// <summary>Puts an alert into a configured text: {0} is its title and {1} its message.</summary>
internal static partial class AlertTemplate
{
    // One pass over the template, so a placeholder-looking text inside the title is never substituted again. Plain
    // substitution rather than string.Format: an HTML body legitimately contains braces.
    public static string Fill(string template, string title, string message) =>
        PlaceholderPattern().Replace(template, match => match.Value == "{0}" ? title : message);

    [GeneratedRegex(@"\{[01]\}")]
    private static partial Regex PlaceholderPattern();
}
