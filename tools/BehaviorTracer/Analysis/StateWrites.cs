using BehaviorTracer.Model;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BehaviorTracer.Analysis;

/// <summary>
///     What code changes of the state a module keeps: a write of a member, a change of a collection, a call on a set, a
///     statement past the change tracker. A setter with a body is left to walk.
/// </summary>
internal sealed class StateWrites(ProgramIndex index, Evaluator evaluator, Subjects subjects, EffectLog log)
{
    private readonly RowChanges _rows = new(index.Persistence);

    public static bool IsStep(SyntaxNode node) =>
        node.Kind() is SyntaxKind.PreIncrementExpression or SyntaxKind.PreDecrementExpression
            or SyntaxKind.PostIncrementExpression or SyntaxKind.PostDecrementExpression;

    public IEnumerable<TraceStep> Assignment(TraceScope scope, AssignmentExpressionSyntax assignment)
    {
        if (assignment.Left is TupleExpressionSyntax targets)
        {
            var values = assignment.Right as TupleExpressionSyntax;
            for (var i = 0; i < targets.Arguments.Count; i++)
            {
                foreach (var step in Write(scope, assignment, targets.Arguments[i].Expression, values?.Arguments[i].Expression))
                {
                    yield return step;
                }
            }

            yield break;
        }

        // A compound assignment combines the right side with what is there, so the right side is not what gets written.
        var whole = assignment.Kind() is SyntaxKind.SimpleAssignmentExpression or SyntaxKind.CoalesceAssignmentExpression;
        foreach (var step in Write(scope, assignment, assignment.Left, whole ? assignment.Right : null))
        {
            yield return step;
        }
    }

    public IEnumerable<TraceStep> Write(TraceScope scope, SyntaxNode at, ExpressionSyntax target, ExpressionSyntax? value)
    {
        var model = scope.Body.Model;
        var symbol = model.GetSymbolInfo(target).Symbol;
        var property = symbol as IPropertySymbol ?? (symbol is IFieldSymbol field ? BackedProperty(scope, field) : null);
        if (property is null || StateOwner(scope, property, target) is not { } owner)
        {
            yield break;
        }

        var written = value is null ? Value.Unknown : evaluator.Evaluate(value, model, scope.Frame);
        var building = Builds(scope, at, target);
        var receiver = MethodResolver.ReceiverOf(target);
        var declaredByValue = index.Persistence.IsValue(property.ContainingType);

        // A value that is only being built is stored nowhere yet: the write of the owner that takes it lists it. A change
        // of a stored value is a change of the member it lives under. A member that leads to dependents keeps no column of
        // its owner, because the key is the dependent's: assigning it inserts or deletes their rows, which are listed below.
        List<Condition>? when;
        if ((declaredByValue && building) || index.Persistence.DependentOf(property.ContainingType, PersistenceModel.Held(property.Type)) is not null)
        {
            when = log.TryOpen(scope, at, out var open, out _) ? open : null;
        }
        else if (declaredByValue && subjects.HolderOf(scope, receiver, property.ContainingType) is { } holder)
        {
            when = log.Emit(scope, at, EffectKind.Writes, $"{holder.Entity}.{holder.Member}", null);
        }
        else
        {
            when = log.Emit(scope, at, EffectKind.Writes, $"{owner}.{property.Name}", written is ConstantValue ? written.ToString() : null);
        }

        if (when is null)
        {
            yield break;
        }

        var holdsNothing = building || PathConditions.RequiresNull(at, scope.Body.Node, target);
        EmitRows(scope, at, _rows.OfAssignment(property.ContainingType, property.Type, value, written, holdsNothing));

        // A setter with a body does more than store; a write to the backing field does not run it.
        if (symbol is IPropertySymbol && property.SetMethod is { } setter)
        {
            var subject = new Subject(
                subjects.RowOn(Subjects.WrittenObject(scope, target), property.ContainingType), building,
                declaredByValue ? subjects.HolderOf(scope, receiver, property.ContainingType) : null,
                Subjects.TypesAt(scope, receiver, setter));
            yield return new TraceStep(
                ProgramIndex.Key(setter), [written], MethodResolver.ConcreteTypeOf(receiver, scope.Frame, model), subject,
                scope.Via, when);
        }
    }

    // What the card calls the type whose state a write changes: a domain or row type by its own name, and a base class
    // of a row type by the name of the row the write works on. Null when the write changes no such state.
    private string? StateOwner(TraceScope scope, IPropertySymbol property, ExpressionSyntax target)
    {
        var declaring = property.ContainingType;
        var ownName = property.ContainingNamespace?.ToString()?.Contains(Conventions.DomainNamespacePart, StringComparison.Ordinal) == true
                      || index.Persistence.IsRow(declaring);
        return ownName ? declaring.Name : subjects.RowOn(Subjects.WrittenObject(scope, target), declaring)?.Name;
    }

    // A write to an object that is only being built: in its initializer, or to an object that is new.
    private bool Builds(TraceScope scope, SyntaxNode at, ExpressionSyntax target) =>
        at.Parent is InitializerExpressionSyntax || subjects.IsNewObject(scope, MethodResolver.ReceiverOf(target));

    // The property that shows what a field holds (_entries behind Entries). Inside its own accessor the write of the
    // field is the write of the property, which is listed already.
    private static IPropertySymbol? BackedProperty(TraceScope scope, IFieldSymbol field)
    {
        var name = field.Name.TrimStart('_');
        if (field.IsStatic || name.Length == 0)
        {
            return null;
        }

        var property = field.ContainingType.GetMembers(char.ToUpperInvariant(name[0]) + name[1..]).OfType<IPropertySymbol>().FirstOrDefault();
        var accessorOf = (scope.Body.Model.GetDeclaredSymbol(scope.Body.Node) as IMethodSymbol)?.AssociatedSymbol;
        return SymbolEqualityComparer.Default.Equals(accessorOf, property) ? null : property;
    }

    // A list of values that nothing stores (in a request, in a local dictionary) is no write of anything.
    private Holder? StoredHolder(TraceScope scope, IPropertySymbol property, ExpressionSyntax collection) =>
        StateOwner(scope, property, collection) is { } owner ? new Holder(owner, property.Name) : null;

    // A change of a collection the domain type owns (_photos.Remove) is a change of that aggregate. A change of a
    // collection of dependents inserts or deletes their rows once it is saved, a change of a collection of values is a
    // change of the member that holds it.
    public void CollectionMutation(TraceScope scope, InvocationExpressionSyntax call, IMethodSymbol shown)
    {
        var model = scope.Body.Model;
        if (!Conventions.CollectionMutators.Contains(shown.Name)
            || shown.ContainingType.ContainingNamespace?.ToString() != "System.Collections.Generic"
            || call.Expression is not MemberAccessExpressionSyntax { Expression: var collection }
            || model.GetSymbolInfo(collection).Symbol is not { Kind: SymbolKind.Field or SymbolKind.Property } member)
        {
            return;
        }

        if (InDomainType(scope))
        {
            log.Emit(scope, call, EffectKind.Mutates, $"{ConditionText.Compact(collection)}.{shown.Name}", null);
        }

        if (model.GetTypeInfo(collection).Type is not { } type)
        {
            return;
        }

        var property = member as IPropertySymbol ?? BackedProperty(scope, (IFieldSymbol)member);
        if (property is not null && index.Persistence.IsValue(PersistenceModel.Held(type)))
        {
            var holder = index.Persistence.IsValue(member.ContainingType)
                ? subjects.HolderOf(scope, MethodResolver.ReceiverOf(collection), member.ContainingType)
                : StoredHolder(scope, property, collection);
            if (holder is { } held)
            {
                log.Emit(scope, call, EffectKind.Writes, $"{held.Entity}.{held.Member}", null);
            }

            return;
        }

        var building = subjects.IsNewObject(scope, MethodResolver.ReceiverOf(collection));
        EmitRows(scope, call, _rows.OfCollectionCall(member.ContainingType, type, shown.Name, building));
    }

    private static bool InDomainType(TraceScope scope)
    {
        var owner = scope.Body.Node.Ancestors().OfType<BaseTypeDeclarationSyntax>().FirstOrDefault();
        return owner is not null
               && scope.Body.Model.GetDeclaredSymbol(owner)?.ContainingNamespace?.ToString()?.Contains(Conventions.DomainNamespacePart, StringComparison.Ordinal) == true;
    }

    public void DatabaseChange(TraceScope scope, InvocationExpressionSyntax call, IMethodSymbol shown)
    {
        if (shown.ContainingType.Name == Conventions.DbSetType && shown.Name is "Add" or "AddRange")
        {
            log.Emit(scope, call, EffectKind.Inserts, scope.Frame.Subject.Bound(shown.ContainingType.TypeArguments[0]).Name, null);
        }
        else if (shown.ContainingType.Name == Conventions.DbSetType && shown.Name is "Remove" or "RemoveRange")
        {
            EmitRows(scope, call, _rows.OfDeletion(scope.Frame.Subject.Bound(shown.ContainingType.TypeArguments[0])));
        }
        else if (Conventions.RawSql.Contains(shown.Name))
        {
            log.Emit(scope, call, EffectKind.BulkSql, shown.Name, null);
        }
        else
        {
            SetBased(scope, call, shown);
        }
    }

    // A statement past the change tracker that names its rows by type: a set-based delete or update, or a property such an
    // update sets.
    public void SetBased(TraceScope scope, InvocationExpressionSyntax call, IMethodSymbol shown)
    {
        var deletes = Conventions.SetBasedDeletes.Contains(shown.Name);
        if (!deletes && !Conventions.SetBasedUpdates.Contains(shown.Name))
        {
            SetBasedWrite(scope, call, shown);
            return;
        }

        log.Emit(scope, call, EffectKind.BulkSql, shown.Name, null);
        if (deletes)
        {
            SetBasedDelete(scope, call);
        }
    }

    // A set-based delete names its rows by the type of the query it runs on. The database takes their dependents with them.
    private void SetBasedDelete(TraceScope scope, InvocationExpressionSyntax call)
    {
        if (MethodResolver.ReceiverOf(call.Expression) is { } query
            && scope.Body.Model.GetTypeInfo(query).Type is { } type)
        {
            EmitRows(scope, call, _rows.OfSetBasedDeletion(scope.Frame.Subject.Bound(PersistenceModel.Held(type))));
        }
    }

    // A set-based update names each property it writes: SetProperty(x => x.Status, ..) on the setters of the row type.
    private void SetBasedWrite(TraceScope scope, InvocationExpressionSyntax call, IMethodSymbol shown)
    {
        if (shown.Name != Conventions.SetProperty
            || shown.ContainingType.TypeArguments is not [var row]
            || shown.ContainingType.ContainingNamespace?.ToDisplayString().StartsWith(Conventions.MapperNamespace, StringComparison.Ordinal) != true
            || call.ArgumentList.Arguments is not [{ Expression: LambdaExpressionSyntax { ExpressionBody: { } body } }, var value]
            || body.DescendantNodesAndSelf().OfType<MemberAccessExpressionSyntax>().LastOrDefault() is not { } member)
        {
            return;
        }

        var written = evaluator.Evaluate(value.Expression, scope.Body.Model, scope.Frame);
        var name = member.Name.Identifier.Text;
        log.Emit(
            scope, call, EffectKind.Writes, $"{scope.Frame.Subject.Bound(row).Name}.{name}",
            written is ConstantValue ? written.ToString() : null);
    }

    private void EmitRows(TraceScope scope, SyntaxNode at, IEnumerable<RowChange> changes)
    {
        foreach (var change in changes)
        {
            log.Emit(scope, at, change.Kind, change.Row, null);
        }
    }
}
