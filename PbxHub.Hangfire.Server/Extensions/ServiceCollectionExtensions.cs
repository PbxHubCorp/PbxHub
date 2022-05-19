using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.EntityFrameworkCore;
using PbxHub.Portal;

namespace PbxHub.Hangfire.Server.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddPbxHubHangfire(this IServiceCollection services)
    {
        services.AddScoped<IReportScheduler, ReportScheduler>();
    }

    public static IServiceCollection AddHangfireServerConnection(this IServiceCollection services,
        string hangfireServerConnectionString)
        => services.AddHangfire(config =>
            config.UsePostgreSqlStorage(hangfireServerConnectionString));

    internal static IServiceCollection RegisterHangfireServer(this IServiceCollection services,
        IConfiguration configuration)
        => services
            .AddHangfire(x =>
                x.SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
                    .UseColouredConsoleLogProvider()
                    .UseSimpleAssemblyNameTypeSerializer()
                    .UseRecommendedSerializerSettings()
                    .UsePostgreSqlStorage(configuration.GetConnectionString("SchedulerConnection")))
            .AddHangfireServer();

    internal static IServiceCollection RegisterStorage(this IServiceCollection services, IConfiguration configuration)
        => services.AddEntityFrameworkNpgsql()
            .AddDbContext<HangfireDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("SchedulerConnection")));

    

}