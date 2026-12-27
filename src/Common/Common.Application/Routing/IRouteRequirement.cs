namespace Common.Application.Routing;

/// <summary>
///     Metadata of an endpoint that asks something beside a scope, such as a feature flag that has to be on. The API
///     document writes it on the operation, so a client knows which routes are closed to it without calling them.
/// </summary>
public interface IRouteRequirement
{
    /// <summary>The extension of the operation that lists the requirements of this kind, such as <c>x-required-features</c>.</summary>
    string Extension { get; }

    /// <summary>What is asked, by the name the clients know it by.</summary>
    string Value { get; }
}
