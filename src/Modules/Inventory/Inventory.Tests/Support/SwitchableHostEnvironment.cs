using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;

namespace Inventory.Tests.Support;

/// <summary>The host's own environment, except that it answers Production while <paramref name="actsAsProduction" /> does.</summary>
internal sealed class SwitchableHostEnvironment(IHostEnvironment inner, Func<bool> actsAsProduction) : IHostEnvironment
{
    public string EnvironmentName
    {
        get => actsAsProduction() ? Environments.Production : inner.EnvironmentName;
        set => inner.EnvironmentName = value;
    }

    public string ApplicationName
    {
        get => inner.ApplicationName;
        set => inner.ApplicationName = value;
    }

    public string ContentRootPath
    {
        get => inner.ContentRootPath;
        set => inner.ContentRootPath = value;
    }

    public IFileProvider ContentRootFileProvider
    {
        get => inner.ContentRootFileProvider;
        set => inner.ContentRootFileProvider = value;
    }
}
