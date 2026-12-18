namespace Common.Application.Options;

// Two marks for a setting whose name says it may hold a secret (Password, ClientSecret, ApiKey, ConnectionString).
// ReferenceGenerators fails on such a name that carries neither, so a new credential cannot reach the settings
// reference unmarked.

/// <summary>
///     The setting holds a secret: a password, a key, a token or a connection string. The deployment's secret store
///     delivers it, the settings reference marks it, and nothing may log or echo it. It never has a value written in the code.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class SecretSettingAttribute : Attribute;

/// <summary>The name of the setting says it may hold a secret and it does not. The reason is the sentence that says why.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class PublicSettingAttribute(string reason) : Attribute
{
    public string Reason { get; } = reason;
}
