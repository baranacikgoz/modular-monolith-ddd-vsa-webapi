using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Common.Tests.Helpers;

/// <summary>
///     Names, texts, emails and phone numbers for the tests of the modules, the same on every run. Each call of a test gives a
///     value no other call of that test gave, so a test that seeds three stores gets three names. A value is numbered like an
///     identifier from <see cref="TestIds" />; a test that checks one value writes it as a literal.
/// </summary>
public static class TestData
{
    public static string CompanyName() => string.Create(CultureInfo.InvariantCulture, $"Company {TestSequence.Next()}");

    public static string ProductName() => string.Create(CultureInfo.InvariantCulture, $"Product {TestSequence.Next()}");

    public static string Color() => string.Create(CultureInfo.InvariantCulture, $"Color {TestSequence.Next()}");

    public static string Sentence() => string.Create(CultureInfo.InvariantCulture, $"A sentence that describes item {TestSequence.Next()}.");

    public static string FullAddress() => string.Create(CultureInfo.InvariantCulture, $"{TestSequence.Next()} Test Street, Test City");

    /// <summary>A lowercase email that no other call, in this test or in another, returns: the services behind a test (Keycloak) are shared by all of them.</summary>
    public static string Email() => $"user-{TestIds.Token()}@example.com";

    /// <summary>
    ///     A Turkish mobile number of the form the API takes (<c>905</c> and nine digits). Derived from the test and the call, so
    ///     that two tests of a shared Keycloak do not take one; the nine digits are the first of a hash, not a random draw.
    /// </summary>
    public static string PhoneNumber()
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(string.Create(CultureInfo.InvariantCulture, $"{TestSequence.TestName}:{TestSequence.Next()}")));
        var digits = 100_000_000 + (BitConverter.ToUInt32(hash, 0) % 900_000_000);
        return "905" + digits.ToString(CultureInfo.InvariantCulture);
    }
}
