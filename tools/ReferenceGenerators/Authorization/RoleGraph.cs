namespace ReferenceGenerators.Authorization;

/// <summary>The realm roles and the roles they include: who holds a role through another one.</summary>
internal sealed class RoleGraph
{
    private readonly Dictionary<string, RealmRole> _roles;

    public RoleGraph(IEnumerable<RealmRole> roles)
    {
        _roles = roles.ToDictionary(r => r.Name, StringComparer.Ordinal);
    }

    /// <summary>The roles a holder of <paramref name="role" /> holds too, through composites, all the way down.</summary>
    public IReadOnlyList<string> Included(string role)
    {
        var found = new SortedSet<string>(StringComparer.Ordinal);
        var pending = new Stack<string>([role]);
        while (pending.TryPop(out var current))
        {
            if (!_roles.TryGetValue(current, out var known))
            {
                continue;
            }

            foreach (var composite in known.Composites.Where(found.Add))
            {
                pending.Push(composite);
            }
        }

        return [.. found];
    }

    /// <summary>A user passes a role policy through the role itself or through any role that includes it.</summary>
    public HashSet<string> RolesThatPass(string role)
    {
        var passing = new HashSet<string>(StringComparer.Ordinal) { role };
        passing.UnionWith(_roles.Keys.Where(candidate => Included(candidate).Contains(role, StringComparer.Ordinal)));
        return passing;
    }
}
