using ReferenceGenerators.Reflection;

namespace ReferenceGenerators.Glossary;

/// <summary>
///     The words of the business for what the code records and asks: the <c>BusinessTerm</c> of every domain event,
///     integration event and inter-module request, read from the compiled host. The gate that a new symbol has a term is an
///     architecture test of the template (<c>BusinessTermTests</c>), so this document reports what is missing and does not
///     decide on it.
/// </summary>
internal sealed class BusinessGlossaryGenerator(Lazy<HostModel> host) : IReferenceGenerator
{
    public string Name => "business-glossary";

    public GeneratedReference Generate()
    {
        var model = host.Value;
        var entries = model.Symbols()
            .Select(symbol => new GlossaryEntry(
                symbol.Kind,
                TypeFacts.DisplayName(symbol.Type),
                symbol.Type.Name,
                model.Solution.ModuleOf(symbol.Type),
                TypeFacts.BusinessTerm(symbol.Type)))
            .OrderBy(entry => entry.Kind)
            .ThenBy(entry => entry.Symbol, StringComparer.Ordinal)
            .ToList();

        var missing = entries.Where(entry => string.IsNullOrWhiteSpace(entry.Term)).Select(entry => entry.Symbol).ToList();
        var glossary = new BusinessGlossary(1, entries, missing);

        var summary =
            $"{entries.Count} symbols ({entries.Count(e => e.Kind == SymbolKind.DomainEvent)} domain events, {entries.Count(e => e.Kind == SymbolKind.IntegrationEvent)} integration events, {entries.Count(e => e.Kind == SymbolKind.InterModuleRequest)} inter-module requests), {missing.Count} without a term.";

        return new GeneratedReference(glossary, model.Solution.Problems, summary);
    }
}
