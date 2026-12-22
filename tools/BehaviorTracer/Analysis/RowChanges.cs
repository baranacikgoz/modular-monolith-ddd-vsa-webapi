using BehaviorTracer.Model;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BehaviorTracer.Analysis;

internal sealed record RowChange(EffectKind Kind, string Row);

/// <summary>
///     Which rows a change in memory inserts and deletes once it is saved, by the persistence model. The rows a call or an
///     assignment is given come with their own types: a table that holds derived rows is named by none of them.
/// </summary>
internal sealed class RowChanges(PersistenceModel model)
{
    /// <summary>
    ///     A new value of a member that holds dependents: their rows are inserted, and the rows of what was held before are
    ///     deleted, unless the member holds nothing, because the owner is only being built or the code assigns it only when
    ///     it is null. A null or an empty collection inserts nothing.
    /// </summary>
    public IEnumerable<RowChange> OfAssignment(ITypeSymbol owner, ITypeSymbol memberType, IReadOnlyList<ITypeSymbol> given, ExpressionSyntax? value, Value written, bool holdsNothing)
    {
        var held = PersistenceModel.Held(memberType);
        if (model.DependentOf(owner, held) is not { } dependent)
        {
            return [];
        }

        var empty = written is ConstantValue { Content: null } || value is CollectionExpressionSyntax { Elements.Count: 0 };
        var inserted = empty ? [] : OfInsertion(given);
        return holdsNothing ? inserted : inserted.Concat(Removal(dependent, [held]));
    }

    /// <summary>An element added to or taken from a collection of dependents. An owner that is only being built loses none.</summary>
    public IEnumerable<RowChange> OfCollectionCall(ITypeSymbol owner, ITypeSymbol collectionType, IReadOnlyList<ITypeSymbol> given, string method, bool building)
    {
        if (model.DependentOf(owner, PersistenceModel.Held(collectionType)) is not { } dependent)
        {
            return [];
        }

        if (Conventions.CollectionAdders.Contains(method))
        {
            return OfInsertion(given);
        }

        return building ? [] : Removal(dependent, given);
    }

    public static IEnumerable<RowChange> OfInsertion(IReadOnlyList<ITypeSymbol> rows) =>
        rows.Select(row => new RowChange(EffectKind.Inserts, row.Name));

    /// <summary>Rows deleted through their set, with every row that goes with them.</summary>
    public IEnumerable<RowChange> OfDeletion(IReadOnlyList<ITypeSymbol> rows) =>
        rows.SelectMany(row => model.DeletedWith(row).Prepend(row.Name)).Distinct().Select(name => new RowChange(EffectKind.Deletes, name));

    /// <summary>Rows deleted by a set-based statement, with what the database deletes along with them.</summary>
    public IEnumerable<RowChange> OfSetBasedDeletion(ITypeSymbol row) =>
        model.DeletedByTheDatabaseWith(row).Prepend(row.Name).Select(name => new RowChange(EffectKind.Deletes, name));

    // A dependent that does not cascade stays in the database when its principal lets go of it.
    private IEnumerable<RowChange> Removal(Dependent dependent, IReadOnlyList<ITypeSymbol> rows) =>
        dependent.Cascades ? OfDeletion(rows) : [];
}
