using System.Reflection;
using Common.Domain.DataProtection;
using Common.Domain.Events;
using Xunit;

namespace Host.Tests;

// AuditLog stores a domain event as it is raised. A member that holds personal or sensitive data and carries no
// marker is written there in clear text, and deleting an account does not reach it.
public class AuditLogRedactionCoverageTests
{
    // Members that match by name and hold neither a credential nor personal data.
    private static readonly HashSet<string> NotPersonalData = new(StringComparer.Ordinal);

    private static readonly List<Type> Types = LoadOwnTypes();

    [Fact]
    public void DomainEventMembersHoldingPersonalData_AreMarked()
    {
        // UnknownDomainEvent stands in for a stored row whose type is gone; it is never raised.
        var events = Types
            .Where(t => !t.IsAbstract && t.IsSubclassOf(typeof(DomainEvent)) && t != typeof(UnknownDomainEvent))
            .ToList();
        Assert.NotEmpty(events);

        var unmarked = events
            .SelectMany(PersonalDataMembers.In)
            .Where(p => !p.IsDefined(typeof(PiiDataAttribute)) && !p.IsDefined(typeof(SensitiveDataAttribute)))
            .Select(p => $"{p.DeclaringType!.FullName}.{p.Name}")
            .Where(name => !NotPersonalData.Contains(name))
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToList();

        Assert.True(unmarked.Count == 0,
            $"Domain event members written to AuditLog in clear text:{Environment.NewLine}{string.Join(Environment.NewLine, unmarked)}");
    }

    // The audit write replaces a marked value with text, so a marked member must be able to hold it.
    [Fact]
    public void MarkedMembers_AreText()
    {
        var offenders = Types
            .SelectMany(t => t.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .Where(p => p.IsDefined(typeof(PiiDataAttribute)) || p.IsDefined(typeof(SensitiveDataAttribute)))
            .Where(p => p.PropertyType != typeof(string) && !p.PropertyType.IsAssignableFrom(typeof(string[])))
            .Select(p => $"{p.DeclaringType!.FullName}.{p.Name}")
            .ToList();

        Assert.True(offenders.Count == 0, $"Marked members that are not text: {string.Join(", ", offenders)}.");
    }

    // Every assembly of this solution next to the tests (the ones built here ship a symbol file), loaded or not: the
    // modules are found at run time, so no assembly references them.
    private static List<Type> LoadOwnTypes()
    {
        return Directory.EnumerateFiles(AppContext.BaseDirectory, "*.pdb")
            .Select(Path.GetFileNameWithoutExtension)
            .Where(name => File.Exists(Path.Combine(AppContext.BaseDirectory, $"{name}.dll")))
            .SelectMany(name => Assembly.Load(name!).GetTypes())
            .ToList();
    }
}
