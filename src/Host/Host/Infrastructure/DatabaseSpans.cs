using System.Diagnostics;

namespace Host.Infrastructure;

/// <summary>Names the span of a database command after what the command does.</summary>
internal static class DatabaseSpans
{
    public static void NameAfterStatement(Activity span, string sql)
    {
        if (VerbOf(sql) is { } verb)
        {
            span.DisplayName = $"{verb} {span.DisplayName}";
            span.SetTag("db.command_type", verb);
        }
    }

    // EF Core writes the tag of a query as lines of comment before the statement.
    private static string? VerbOf(string sql)
    {
        foreach (var line in sql.AsSpan().EnumerateLines())
        {
            var statement = line.TrimStart();
            if (!statement.IsEmpty && !statement.StartsWith("--"))
            {
                var end = statement.IndexOfAny(' ', ';');
                return (end < 0 ? statement : statement[..end]).ToString();
            }
        }

        return null;
    }
}
