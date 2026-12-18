using System.Reflection;
using Common.Domain;
using Common.Domain.Events;
using Common.IntegrationEvents;
using Common.InterModuleRequests.Contracts;
using Xunit;

namespace Common.Tests.Architecture;

#pragma warning disable CA1515 // Consider making public types internal

/// <summary>
/// The business glossary is written from <see cref="BusinessTermAttribute" />, so every type that says what happened or
/// what is asked carries its name in the business's own words. A new domain event, integration event or inter-module
/// request without one breaks the build here, not the glossary later.
/// </summary>
public sealed class BusinessTermTests
{
    private static List<Type> Classes { get; } = SolutionAssemblies.All
        .SelectMany(SolutionAssemblies.LoadableTypes)
        .Where(type => type is { IsClass: true, IsAbstract: false })
        .ToList();

    [Fact]
    public void EveryDomainEvent_HasABusinessTerm()
    {
        AssertAllNamed("domain events", Classes.Where(type => type.IsAssignableTo(typeof(DomainEvent))));
    }

    [Fact]
    public void EveryIntegrationEvent_HasABusinessTerm()
    {
        AssertAllNamed("integration events", Classes.Where(type => type.IsAssignableTo(typeof(IntegrationEvent))));
    }

    [Fact]
    public void EveryInterModuleRequest_HasABusinessTerm()
    {
        AssertAllNamed(
            "inter-module requests",
            Classes.Where(type => type.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IInterModuleRequest<>))));
    }

    private static void AssertAllNamed(string kind, IEnumerable<Type> types)
    {
        var all = types.ToList();
        Assert.NotEmpty(all);

        var problems = all
            .Select(type => (Type: type, Term: type.GetCustomAttribute<BusinessTermAttribute>(inherit: false)?.Name))
            .Select(pair => (pair.Type, Problem: ProblemWith(pair.Term)))
            .Where(pair => pair.Problem is not null)
            .Select(pair => $"{pair.Type.FullName}: {pair.Problem}")
            .Order(StringComparer.Ordinal)
            .ToList();

        Assert.True(
            problems.Count == 0,
            $"Every one of the {kind} carries [BusinessTerm(\"...\")] with one Turkish line that names it (never an endpoint):\n"
            + string.Join("\n", problems));
    }

    private static string? ProblemWith(string? term)
    {
        if (term is null)
        {
            return "has no [BusinessTerm]";
        }

        if (string.IsNullOrWhiteSpace(term))
        {
            return "the business term is blank";
        }

        if (term.Contains('\n', StringComparison.Ordinal) || term.Contains('\r', StringComparison.Ordinal))
        {
            return "the business term is more than one line";
        }

        return term != term.Trim() ? "the business term has spaces around it" : null;
    }
}
