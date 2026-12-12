using System.Security.Cryptography;
using System.Text;
using Common.Infrastructure.Security;

namespace IAM.Infrastructure.Auth.ApiKey;

/// <summary>The raw key: <c>ak_</c> and 32 random bytes. Shown once, stored only as its SHA-256.</summary>
public sealed record ApiKeySecret(string Value, string Hash, string Hint)
{
    private const string Prefix = "ak_";
    private const int HintLength = 7;

    // 32 bytes as base64url without padding.
    private const int BodyLength = 43;

    public static ApiKeySecret Generate()
    {
        var value = Prefix + SecretGenerator.GenerateSecret();
        return new ApiKeySecret(value, HashOf(value), value[..HintLength]);
    }

    /// <summary>Anything else is refused before the database is asked.</summary>
    public static bool HasKeyShape(string value)
    {
        return value.Length == Prefix.Length + BodyLength && value.StartsWith(Prefix, StringComparison.Ordinal);
    }

    public static string HashOf(string value)
    {
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    }
}
