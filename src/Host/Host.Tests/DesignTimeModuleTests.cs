using Common.Infrastructure.Modules;
using Host.Configurations;
using Host.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Host.Tests;

// EF.IsDesignTime is one value for the whole process, so nothing else runs while this does.
[CollectionDefinition("DesignTime", DisableParallelization = true)]
public sealed class DesignTimeCollection;

[Collection("DesignTime")]
public sealed class DesignTimeModuleTests
{
    [Fact]
    public void AddModules_AtDesignTime_LoadsEveryModuleWhateverIsSelected()
    {
        var everything = LoadedModules("*");
        var selected = LoadedModules("IAM");

        List<string> atDesignTime;
        EF.IsDesignTime = true;
        try
        {
            atDesignTime = LoadedModules("IAM");
        }
        finally
        {
            EF.IsDesignTime = false;
        }

        Assert.NotEqual(everything, selected);
        Assert.Equal(everything, atDesignTime);
    }

    private static List<string> LoadedModules(string selection)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ContentRootPath = AppContext.BaseDirectory
        });
        builder.AddConfigurations([$"--TestModuleOverride={selection}"]);

        builder.Services.AddModules(builder.Configuration);

        return builder.Services
            .Where(descriptor => descriptor.ServiceType == typeof(IModule))
            .Select(descriptor => ((IModule)descriptor.ImplementationInstance!).Name)
            .Order(StringComparer.Ordinal)
            .ToList();
    }
}
