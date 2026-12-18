using System.Reflection;
using System.Runtime.Loader;
using Common.Application.Options;
using Common.Infrastructure.Modules;
using Host.Middlewares;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using SharpGrip.FluentValidation.AutoValidation.Endpoints.Extensions;

namespace Host.Infrastructure;

internal static partial class Setup
{
    public static IServiceCollection AddModules(this IServiceCollection services, IConfiguration configuration)
    {
        var executingDir = Path.GetDirectoryName(typeof(Program).Assembly.Location) ??
                           AppDomain.CurrentDomain.BaseDirectory;
        var dllFiles = Directory.GetFiles(executingDir, "*.dll");

        using var loggerFactory = LoggerFactory.Create(b => b.AddConsole());
        var bootLogger = loggerFactory.CreateLogger(typeof(Setup).FullName!);

        foreach (var dll in dllFiles)
        {
            try
            {
                var assemblyName = AssemblyName.GetAssemblyName(dll);
                if (assemblyName.Name != null &&
                    !assemblyName.Name.StartsWith("System.", StringComparison.Ordinal) &&
                    !assemblyName.Name.StartsWith("Microsoft.", StringComparison.Ordinal))
                {
                    AssemblyLoadContext.Default.LoadFromAssemblyName(assemblyName);
                }
            }
            catch (Exception ex)
            {
                var fileName = Path.GetFileName(dll);
                LogAssemblyLoadFailed(bootLogger, fileName, ex);
            }
        }

        var (activeModulesConfig, loadAll) = GetEnabledModuleNames(configuration);

        if (!loadAll && (activeModulesConfig == null || activeModulesConfig.Count == 0))
        {
            throw new InvalidOperationException(
                "Modules configuration is missing or invalid. Use '*' or an array of module names.");
        }

        var rateLimitingPolicies = new List<IEnumerable<Action<RateLimiterOptions, CustomRateLimitingOptions>>>();
        var modulesToLoad = new List<IModule>();
        var modulesToSkip = new List<string>();

        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            foreach (var moduleType in GetLoadableTypes(assembly))
            {
                if (typeof(IModule).IsAssignableFrom(moduleType) && !moduleType.IsInterface && !moduleType.IsAbstract)
                {
                    var module = (IModule)Activator.CreateInstance(moduleType)!;

                    if (module is ICoreModule || loadAll || (activeModulesConfig != null && activeModulesConfig.Contains(module.Name)))
                    {
                        modulesToLoad.Add(module);
                    }
                    else
                    {
                        modulesToSkip.Add(module.Name);
                    }
                }
            }
        }

        var discoveredNames = modulesToLoad
            .Select(m => m.Name)
            .Concat(modulesToSkip)
            .ToHashSet(StringComparer.Ordinal);

        if (!loadAll && activeModulesConfig != null)
        {
            foreach (var requested in activeModulesConfig)
            {
                if (!discoveredNames.Contains(requested))
                {
                    LogUnknownModuleRequested(bootLogger, requested);
                }
            }
        }

        ValidateAuditLogRetentionOverrides(configuration, discoveredNames);

        var orderedModules = modulesToLoad.OrderBy(m => m.StartupPriority).ToList();
        foreach (var module in orderedModules)
        {
            module.AddServices(services, configuration);
            services.AddSingleton(module);

            if (module.RateLimitingPolicies != null)
            {
                rateLimitingPolicies.Add(module.RateLimitingPolicies);
            }
        }

        services.AddSingleton(new ModuleRegistry(orderedModules, orderedModules.Select(m => m.Name).ToList(),
            modulesToSkip));

        services.AddCustomRateLimiting(configuration, rateLimitingPolicies.ToArray());
        services.AddFluentValidationAutoValidation();

        return services;
    }

    public static IApplicationBuilder UseModules(this WebApplication app)
    {
        var registry = app.Services.GetRequiredService<ModuleRegistry>();

        var loaded = string.Join(", ", registry.OrderedModules.Select(m => m.Name));
        LogModulesLoaded(app.Logger, loaded);

        if (registry.SkippedModuleNames.Count > 0)
        {
            var skipped = string.Join(", ", registry.SkippedModuleNames);
            LogModulesSkipped(app.Logger, skipped);
        }

        foreach (var module in registry.OrderedModules)
        {
            module.UseModule(app);
        }

        return app;
    }

    public static IApplicationBuilder MapModuleEndpoints(this WebApplication app)
    {
        var registry = app.Services.GetRequiredService<ModuleRegistry>();
        foreach (var module in registry.OrderedModules)
        {
            module.MapEndpoints(app);
        }

        return app;
    }

    private static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException e)
        {
            return e.Types.Where(t => t != null)!;
        }
    }

    public static Assembly[] GetActiveModuleAssemblies(this IServiceCollection services)
    {
        var activeModuleNames = new HashSet<string> { "Common" };

        var registry =
            services.LastOrDefault(d => d.ServiceType == typeof(ModuleRegistry))?.ImplementationInstance as
                ModuleRegistry;
        if (registry != null)
        {
            foreach (var mod in registry.ActiveModuleNames)
            {
                activeModuleNames.Add(mod);
            }
        }

        // Pre-compute prefixes to avoid per-assembly string allocations in the filter loop.
        var activePrefixes = activeModuleNames.Select(m => m + ".").ToList();

        return AppDomain.CurrentDomain.GetAssemblies()
            .Where(a =>
            {
                var name = a.GetName().Name;
                if (name == null)
                {
                    return false;
                }

                return activeModuleNames.Contains(name) ||
                       activePrefixes.Exists(prefix => name.StartsWith(prefix, StringComparison.Ordinal));
            })
            .ToArray();
    }

    /// <summary>True when <paramref name="moduleName" /> was selected for this process (after <see cref="AddModules" />).</summary>
    public static bool IsModuleActive(this IServiceCollection services, string moduleName)
    {
        var registry =
            services.LastOrDefault(d => d.ServiceType == typeof(ModuleRegistry))?.ImplementationInstance as
                ModuleRegistry;

        return registry?.ActiveModuleNames.Contains(moduleName, StringComparer.Ordinal) == true;
    }

    /// <summary>
    ///     Fails startup when <c>AuditLogOptions.PerSchemaRetentionDays</c> references a schema name that
    ///     matches no discovered module, so a typo in the override key cannot silently leave that schema
    ///     on the global default retention.
    /// </summary>
    internal static void ValidateAuditLogRetentionOverrides(IConfiguration configuration,
        IReadOnlyCollection<string> discoveredModuleNames)
    {
        var overrides = configuration.GetSection(nameof(AuditLogOptions)).Get<AuditLogOptions>()?.PerSchemaRetentionDays;
        if (overrides == null || overrides.Count == 0)
        {
            return;
        }

        var unknown = overrides.Keys.Where(k => !discoveredModuleNames.Contains(k)).ToList();
        if (unknown.Count > 0)
        {
            throw new InvalidOperationException(
                $"AuditLogOptions.PerSchemaRetentionDays references unknown schema(s): [{string.Join(", ", unknown)}]. " +
                $"Valid module names are: [{string.Join(", ", discoveredModuleNames.OrderBy(n => n, StringComparer.Ordinal))}].");
        }
    }

    private static (IReadOnlyList<string>? Names, bool LoadAll) GetEnabledModuleNames(IConfiguration configuration)
    {
        var overrideModule = configuration["TestModuleOverride"];
        IReadOnlyList<string>? names;

        if (!string.IsNullOrWhiteSpace(overrideModule))
        {
            names = overrideModule.Split(',', StringSplitOptions.RemoveEmptyEntries);
        }
        else
        {
            names = configuration.GetSection(nameof(ModulesOptions)).Get<ModulesOptions>()?.EnabledModules;
        }

        // A design-time tool ("dotnet ef") builds this host to read every module's model and migrations, so what one
        // deployment runs does not apply to it.
        var loadAll = EF.IsDesignTime || (names != null && names.Contains("*"));
        return (names, loadAll);
    }

    private sealed record ModuleRegistry(
        IReadOnlyList<IModule> OrderedModules,
        IReadOnlyList<string> ActiveModuleNames,
        IReadOnlyList<string> SkippedModuleNames);

    [LoggerMessage(Level = LogLevel.Information, Message = "Loaded modules: [{LoadedModules}]")]
    private static partial void LogModulesLoaded(ILogger logger, string loadedModules);

    [LoggerMessage(Level = LogLevel.Information, Message = "Skipped modules: [{SkippedModules}]")]
    private static partial void LogModulesSkipped(ILogger logger, string skippedModules);

    [LoggerMessage(Level = LogLevel.Warning,
        Message =
            "Failed to load assembly '{AssemblyFileName}', skipping. This may indicate a corrupt or incompatible module binary.")]
    private static partial void LogAssemblyLoadFailed(ILogger logger, string assemblyFileName, Exception ex);

    [LoggerMessage(Level = LogLevel.Warning,
        Message =
            "Module '{ModuleName}' was requested in configuration but no IModule implementation with that name was found. Check for typos.")]
    private static partial void LogUnknownModuleRequested(ILogger logger, string moduleName);
}
