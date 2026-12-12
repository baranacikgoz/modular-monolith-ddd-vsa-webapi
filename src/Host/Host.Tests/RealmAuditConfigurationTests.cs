using System.Text.Json;
using Common.Tests;
using Xunit;

namespace Host.Tests;

// Identity lives in Keycloak, so its own event log is the only durable audit trail for identity events.
// This guards the realm file against silently losing that configuration on a future edit.
public class RealmAuditConfigurationTests
{
    [Fact]
    public void Realm_KeepsIdentityAndAdminEventsEnabledWithRetention()
    {
        using var document = JsonDocument.Parse(File.ReadAllText(TestPaths.RealmFile));
        var root = document.RootElement;

        Assert.True(root.GetProperty("eventsEnabled").GetBoolean());
        Assert.True(root.GetProperty("eventsExpiration").GetInt64() > 0);
        Assert.NotEmpty(root.GetProperty("enabledEventTypes").EnumerateArray());
        Assert.True(root.GetProperty("adminEventsEnabled").GetBoolean());
    }
}
