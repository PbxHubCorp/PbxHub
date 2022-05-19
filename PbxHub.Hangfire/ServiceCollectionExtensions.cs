using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PbxHub.Hangfire.Reporting;
using PbxHub.Portal.Features.Reporting;

namespace PbxHub.Hangfire;

public static class ServiceCollectionExtensions
{
    public static void AddPbxHubHangfire(this IServiceCollection services)
    {
        services.AddScoped<IReportScheduler, ReportScheduler>();
    }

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
}