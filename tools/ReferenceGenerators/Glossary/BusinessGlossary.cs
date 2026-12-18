using ReferenceGenerators.Reflection;

namespace ReferenceGenerators.Glossary;

/// <summary>What the glossary document holds: the business term of every symbol that has to have one.</summary>
/// <param name="Missing">The symbols that have no term. The architecture tests fail on one, so a document of a green build has none.</param>
internal sealed record BusinessGlossary(int Version, IReadOnlyList<GlossaryEntry> Terms, IReadOnlyList<string> Missing);

/// <param name="Symbol">The full name of the type.</param>
/// <param name="Module">The module of the type. Null for a contract that lives in the shared kernel.</param>
/// <param name="Term">The Turkish line the business uses for it. Null when the type has none.</param>
internal sealed record GlossaryEntry(SymbolKind Kind, string Symbol, string Name, string? Module, string? Term);
