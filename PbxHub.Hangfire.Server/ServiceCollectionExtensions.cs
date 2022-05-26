using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PbxHub.Infrastructure.Extensions;

namespace PbxHub.Hangfire.Server;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddHangfireWithStorage(this IServiceCollection services,
        string hangfireServerConnectionString)
        => services.AddHangfire(config =>
            config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
                .UseColouredConsoleLogProvider()
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UsePostgreSqlStorage(hangfireServerConnectionString));

    internal static IServiceCollection RegisterHangfireServer(this IServiceCollection services, IConfiguration configuration)
        => services
            .AddHangfireWithStorage(configuration.GetConnectionString("SchedulerConnection"))
            .AddHangfireServer();
    
    internal static IServiceCollection RegisterDbContext(this IServiceCollection services, IConfiguration configuration)
        => services.AddEntityFrameworkNpgsql()
            .AddDbContext<DefaultDbContext>(options =>
            {
                options.UseNpgsql(configuration.GetConnectionString("SchedulerConnection"));
            });

    /// <summary>
    /// used to keep program file simple. Register IoC services here
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configuration"></param>
    /// <returns></returns>
    internal static IServiceCollection RegisterServices(this IServiceCollection services, IConfiguration configuration)
        => services
            .AddReportProcessing()
            .AddDatabases(configuration);
}