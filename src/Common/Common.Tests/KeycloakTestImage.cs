using System.Security.Cryptography;
using System.Text;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Images;
using Testcontainers.Keycloak;

namespace Common.Tests;

/// <summary>
///     The Keycloak of the tests with the realm of <see cref="TestPaths.RealmFile" /> already imported
///     (<c>keycloak/test.Dockerfile</c>). The image stays on the machine and its name follows from what it is made of, so it
///     is built once for every version of Keycloak and of the realm, and a test process only starts it.
/// </summary>
public static class KeycloakTestImage
{
    private const string Dockerfile = "test.Dockerfile";

    private static readonly string Folder = Path.GetDirectoryName(TestPaths.RealmFile)!;

    /// <summary>Starts a server of its own for the caller, who disposes it.</summary>
    public static async Task<KeycloakContainer> StartAsync()
    {
        var image = new ImageFromDockerfileBuilder()
            .WithName(await NameAsync())
            .WithDockerfileDirectory(Folder)
            .WithDockerfile(Dockerfile)
            .WithBuildArgument("KEYCLOAK_IMAGE", TestImages.Keycloak)
            .WithBuildArgument("ADMIN_USERNAME", KeycloakBuilder.DefaultUsername)
            .WithBuildArgument("ADMIN_PASSWORD", KeycloakBuilder.DefaultPassword)
            .WithImageBuildPolicy(PullPolicy.Missing)
            .WithDeleteIfExists(false)
            .WithCleanUp(false)
            .Build();
        await image.CreateAsync();

        // KeycloakBuilder itself waits for the message that the administrator was created, which this image never logs.
        var container = new KeycloakBuilder(image)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(request =>
                request.ForPath("/health/ready").ForPort(KeycloakBuilder.KeycloakHealthPort)))
            .Build();
        await container.StartAsync();
        return container;
    }

    private static async Task<string> NameAsync()
    {
        using var content = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        content.AppendData(Encoding.UTF8.GetBytes(TestImages.Keycloak));
        content.AppendData(await File.ReadAllBytesAsync(Path.Combine(Folder, Dockerfile)));
        content.AppendData(await File.ReadAllBytesAsync(TestPaths.RealmFile));
        return $"keycloak-with-test-realm:{Convert.ToHexStringLower(content.GetHashAndReset())[..12]}";
    }
}
