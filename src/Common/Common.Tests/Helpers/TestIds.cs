using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Common.Tests.Helpers;

/// <summary>
///     Identifiers for the tests of the modules, the same on every run. The tests of a module hold no random data, because a
///     scenario that is committed and compared must come out the same each time (<c>.claude/rules/08-testing.md</c>, "Scenarios").
///     An identifier is a function of the test and of how many identifiers the test took before: two tests never share one,
///     two calls of one test never share one, and a test that runs twice gets the same sequence. They are written like a
///     version 7 identifier, so they sort in the order they were taken, which a query ordered by identifier relies on.
///     A test that needs one value for the whole class writes a literal.
/// </summary>
public static class TestIds
{
    private const long FirstMilliseconds = 1_767_225_600_000;

    /// <summary>The next identifier of the running test. Replaces <c>Guid.NewGuid()</c> and <c>Guid.CreateVersion7()</c>.</summary>
    public static DefaultIdType Next()
    {
        var position = TestSequence.Next();
        return Build(string.Create(CultureInfo.InvariantCulture, $"{TestSequence.TestName}:{position}"), position);
    }

    /// <summary>
    ///     The identifier of a name: the same name gives the same identifier, in any test. For the code that stands in for another
    ///     module while a request runs in the host, where no test is known to the code: it names the identifier by what the request
    ///     carries, for example the email of the user it provisions.
    /// </summary>
    public static DefaultIdType Named(string name) => Build(name, 1);

    private static DefaultIdType Build(string source, int position)
    {
        var bytes = new byte[16];
        SHA256.HashData(Encoding.UTF8.GetBytes(source)).AsSpan(0, 16).CopyTo(bytes);

        var milliseconds = FirstMilliseconds + position;
        for (var index = 0; index < 6; index++)
        {
            bytes[index] = (byte)(milliseconds >> (8 * (5 - index)));
        }

        bytes[6] = (byte)(0x70 | (bytes[6] & 0x0F));
        bytes[8] = (byte)(0x80 | (bytes[8] & 0x3F));
        return new DefaultIdType(bytes, bigEndian: true);
    }

    /// <summary>The next identifier as thirty-two characters, for the unique name, email or token of one entity.</summary>
    public static string Token() => Next().ToString("N", CultureInfo.InvariantCulture);
}
