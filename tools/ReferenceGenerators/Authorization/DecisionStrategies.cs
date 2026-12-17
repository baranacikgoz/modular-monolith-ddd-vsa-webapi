namespace ReferenceGenerators.Authorization;

/// <summary>How the results of several policies combine into one: the decision strategy Keycloak names on a permission.</summary>
internal interface IDecisionStrategy
{
    /// <summary>The name the realm file writes.</summary>
    string Name { get; }

    Holders Combine(IReadOnlyList<Holders> results);
}

/// <summary>One policy that lets a holder in is enough.</summary>
internal sealed class AffirmativeStrategy : IDecisionStrategy
{
    public string Name => "AFFIRMATIVE";

    public Holders Combine(IReadOnlyList<Holders> results) => results.Aggregate((left, right) => left.Or(right));
}

/// <summary>Every policy has to let a holder in.</summary>
internal sealed class UnanimousStrategy : IDecisionStrategy
{
    public string Name => "UNANIMOUS";

    public Holders Combine(IReadOnlyList<Holders> results) => results.Aggregate((left, right) => left.And(right));
}
