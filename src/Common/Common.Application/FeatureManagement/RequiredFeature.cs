using Common.Application.Routing;

namespace Common.Application.FeatureManagement;

/// <summary>The feature flag that has to be on for a route to answer.</summary>
public sealed record RequiredFeature(string Name) : IRouteRequirement
{
    public string Extension => "x-required-features";

    public string Value => Name;
}
