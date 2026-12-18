using Common.Application.Persistence.Inbox;
using Common.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Common.Tests.Scenarios;

/// <summary>
///     What a save or a statement wrote: the rows (entity, state, changed properties), the domain events, and the keys of
///     the errors stored as data.
/// </summary>
internal sealed record Written(
    IReadOnlyList<string> Rows, IReadOnlyList<string> DomainEvents, IReadOnlyCollection<string> Refusals);

/// <summary>
///     Reads what a save is about to write. A row is an entity: a value it owns or holds as a complex property is part of
///     it, under the name of the member, however the mapper stores it. The domain events are the
///     <see cref="AuditLogEntry" /> rows that <c>OutboxSaveHelper</c> has added to the tracker by then.
/// </summary>
internal static class ScenarioRows
{
    /// <summary>Set by the auditing interceptor on every row, so they say nothing about the scenario.</summary>
    private static readonly HashSet<string> _auditColumns =
        typeof(AuditableEntity).GetProperties().Select(p => p.Name).ToHashSet(StringComparer.Ordinal);

    /// <summary>
    ///     Only an enum or a bool shows its value: it carries business meaning and is the same on every run, where an id, a
    ///     date or a text is random test data or personal data.
    /// </summary>
    public static bool ShowsValue(Type type)
    {
        var plain = Nullable.GetUnderlyingType(type) ?? type;
        return plain.IsEnum || plain == typeof(bool);
    }

    public static bool IsAudit(string property) => _auditColumns.Contains(property);

    public static string Line(string entity, EntityState state, IReadOnlyCollection<string> properties) =>
        properties.Count == 0 ? $"{entity} {state}" : $"{entity} {state}: {string.Join(", ", properties)}";

    public static Written Read(ChangeTracker tracker)
    {
        var domainEvents = new List<string>();
        var refusals = new HashSet<string>(StringComparer.Ordinal);
        var rows = new Dictionary<object, Row>(ReferenceEqualityComparer.Instance);
        var entries = tracker.Entries().ToList();

        foreach (var entry in entries.Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted))
        {
            switch (entry.Entity)
            {
                case AuditLogEntry audit:
                    domainEvents.Add($"{audit.AggregateType}:{audit.EventType}");
                    continue;
                case ProcessedMessage:
                    // The consumer inbox is platform bookkeeping, every consumer scenario would carry it.
                    continue;
            }

            if (entry.State != EntityState.Deleted)
            {
                var added = entry.State == EntityState.Added;
                refusals.UnionWith(ErrorKeysIn(entry.Properties, added));
                refusals.UnionWith(entry.ComplexProperties.SelectMany(c => ErrorKeysIn(c, added)));
            }

            if (entry.Metadata.IsOwned())
            {
                var (owner, member) = OwnerOf(entries, entry);
                RowOf(rows, owner).AddValue(member, entry);
            }
            else
            {
                RowOf(rows, entry).AddOwn(entry);
            }
        }

        return new Written([.. rows.Values.Select(r => r.Text).OfType<string>()], domainEvents, refusals);
    }

    private static IEnumerable<string> ErrorKeysIn(IEnumerable<PropertyEntry> properties, bool added) =>
        properties.Where(p => added || p.IsModified).SelectMany(p =>
        {
            var converter = p.Metadata.GetTypeMapping().Converter;
            return ScenarioErrorKeys.In(
                p.Metadata.ClrType, converter is null ? p.CurrentValue : converter.ConvertToProvider(p.CurrentValue));
        });

    private static IEnumerable<string> ErrorKeysIn(ComplexPropertyEntry complex, bool added) =>
        ErrorKeysIn(complex.Properties, added).Concat(complex.ComplexProperties.SelectMany(c => ErrorKeysIn(c, added)));

    private static Row RowOf(Dictionary<object, Row> rows, EntityEntry entry)
    {
        if (!rows.TryGetValue(entry.Entity, out var row))
        {
            // An owner that did not change itself is changed by the value it owns.
            var state = entry.State is EntityState.Added or EntityState.Deleted ? entry.State : EntityState.Modified;
            rows[entry.Entity] = row = new Row(entry.Metadata.ClrType.Name, state);
        }

        return row;
    }

    // Up the chain of ownership to the entity, keeping the name of the member of that entity the value hangs on.
    private static (EntityEntry Owner, string Member) OwnerOf(List<EntityEntry> entries, EntityEntry owned)
    {
        var current = owned;
        while (true)
        {
            var ownership = current.Metadata.FindOwnership()!;
            var key = ownership.Properties
                .Select(p => current.State == EntityState.Deleted
                    ? current.Property(p.Name).OriginalValue
                    : current.Property(p.Name).CurrentValue)
                .ToList();
            var principal = entries.First(e =>
                ownership.PrincipalEntityType.IsAssignableFrom(e.Metadata)
                && ownership.PrincipalKey.Properties.Select(p => e.Property(p.Name).CurrentValue).SequenceEqual(key));

            if (!principal.Metadata.IsOwned())
            {
                return (principal, ownership.PrincipalToDependent!.Name);
            }

            current = principal;
        }
    }

    private sealed class Row(string entity, EntityState state)
    {
        private readonly SortedSet<string> _properties = new(StringComparer.Ordinal);

        public string? Text => state == EntityState.Modified && _properties.Count == 0 ? null : Line(entity, state, _properties);

        /// <summary>The columns and complex values of the entity itself.</summary>
        public void AddOwn(EntityEntry entry)
        {
            var modified = entry.State == EntityState.Modified;
            foreach (var property in entry.Properties.Where(p => !IsAudit(p.Metadata.Name) && (!modified || p.IsModified)))
            {
                if (ShowsValue(property.Metadata.ClrType))
                {
                    _properties.Add($"{property.Metadata.Name}={property.CurrentValue}");
                }
                else if (modified)
                {
                    _properties.Add(property.Metadata.Name);
                }
            }

            foreach (var complex in entry.ComplexProperties.Where(c => !modified || c.IsModified))
            {
                if (modified)
                {
                    _properties.Add(complex.Metadata.Name);
                }

                AddValues(complex.Metadata.Name, complex, modified);
            }

            foreach (var collection in entry.ComplexCollections.Where(c => modified && c.IsModified))
            {
                _properties.Add(collection.Metadata.Name);
            }
        }

        /// <summary>A value the entity owns, under the member it hangs on.</summary>
        public void AddValue(string member, EntityEntry owned)
        {
            if (state == EntityState.Modified)
            {
                _properties.Add(member);

                // What the old value said is gone with it.
                if (owned.State == EntityState.Deleted)
                {
                    return;
                }
            }

            var modified = owned.State == EntityState.Modified;
            foreach (var property in owned.Properties.Where(p => ShowsValue(p.Metadata.ClrType) && !IsAudit(p.Metadata.Name)
                                                                 && (!modified || p.IsModified)))
            {
                _properties.Add($"{member}.{property.Metadata.Name}={property.CurrentValue}");
            }
        }

        private void AddValues(string member, ComplexPropertyEntry complex, bool modified)
        {
            foreach (var property in complex.Properties.Where(p => ShowsValue(p.Metadata.ClrType) && (!modified || p.IsModified)))
            {
                _properties.Add($"{member}.{property.Metadata.Name}={property.CurrentValue}");
            }

            foreach (var nested in complex.ComplexProperties.Where(c => !modified || c.IsModified))
            {
                AddValues(member, nested, modified);
            }
        }
    }
}
