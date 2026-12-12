using System.Security.Cryptography;

namespace IAM.Infrastructure.Auth.ApiKeys;

/// <summary>
///     The key a caller sends: <c>{prefix}_{id}_{secret}</c>. The id names the key's Keycloak client, the secret is that
///     client's secret.
/// </summary>
public static class ApiKeyFormat
{
    private const int IdByteLength = 8;
    private const int IdLength = IdByteLength * 2;
    private const int SecretMinLength = 16;
    private const int SecretMaxLength = 256;
    private const char Separator = '_';

    public static string NewId() => Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(IdByteLength));

    public static string Compose(string prefix, string id, string secret) => $"{prefix}{Separator}{id}{Separator}{secret}";

    public static bool IsId(string value) => value.Length == IdLength && value.All(char.IsAsciiHexDigitLower);

    /// <summary>False for anything that cannot be a key, so it costs no call to the identity provider.</summary>
    public static bool TryParse(string key, string prefix, out string id, out string secret)
    {
        id = string.Empty;
        secret = string.Empty;

        var idStart = prefix.Length + 1;
        var secretStart = idStart + IdLength + 1;
        var secretLength = key.Length - secretStart;

        if (secretLength is < SecretMinLength or > SecretMaxLength
            || !key.StartsWith(prefix, StringComparison.Ordinal)
            || key[prefix.Length] != Separator
            || key[secretStart - 1] != Separator)
        {
            return false;
        }

        var candidate = key.Substring(idStart, IdLength);
        if (!IsId(candidate))
        {
            return false;
        }

        id = candidate;
        secret = key[secretStart..];
        return true;
    }
}
