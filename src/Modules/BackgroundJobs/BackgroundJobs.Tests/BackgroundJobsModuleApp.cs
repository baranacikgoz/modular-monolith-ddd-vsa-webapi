using Common.Application.Options;
using Common.Tests.Helpers;
using Hangfire;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace BackgroundJobs.Tests;

/// <summary>
///     The tests that run the module. Registering Hangfire in an application configures it for the whole process, so they
///     run alone and give the process back its own job activator when the application is gone.
/// </summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public static class BackgroundJobsModuleCollection
{
    public const string Name = "BackgroundJobsModule";
}

/// <summary>An application that hosts the BackgroundJobs module and nothing else, over a database of the test.</summary>
internal static class BackgroundJobsModuleApp
{
    public static void ForgetTheApplication()
    {
        JobActivator.Current = new JobActivator();
    }

    public static WebApplicationBuilder CreateBuilder(string connectionString)
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["DatabaseOptions:ConnectionString"] = connectionString,
            ["BackgroundJobsOptions:IsServer"] = "false",
            ["BackgroundJobsOptions:PollingFrequencyInSeconds"] = "15",
            ["BackgroundJobsOptions:DashboardPath"] = "/hangfire",
            ["BackgroundJobsOptions:MaxPoolSize"] = "5",
            ["BackgroundJobsOptions:WorkerCount"] = "1"
        });
        builder.Services.Configure<DatabaseOptions>(builder.Configuration.GetSection(nameof(DatabaseOptions)));
        builder.Services.Configure<BackgroundJobsOptions>(builder.Configuration.GetSection(nameof(BackgroundJobsOptions)));
        // The one thing the module takes from the platform that hosts it.
        builder.Services.AddSingleton<TimeProvider>(new TestClock());
        // Hangfire keeps the logger factory of the last application that configured it for the whole process, so it
        // gets one that outlives the application: the other tests of this assembly run Hangfire too.
        builder.Services.AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance);
        new BackgroundJobsModule().AddServices(builder.Services, builder.Configuration);

        return builder;
    }
}
