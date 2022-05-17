using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace PbxHub.Hangfire;

internal static class ServiceCollectionExtensions
{
    internal static IServiceCollection InstallAppServices(this IServiceCollection services, IConfiguration configuration)
        => services
            .AddHangfire(x =>
                x.SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
                    .UseColouredConsoleLogProvider()
                    .UseSimpleAssemblyNameTypeSerializer()
                    .UseRecommendedSerializerSettings()
                    .UsePostgreSqlStorage(configuration.GetConnectionString("SchedulerConnection")))
            .AddHangfireServer();

    internal static IServiceCollection InstallDbContexts(this IServiceCollection services, IConfiguration configuration)
        => services.AddEntityFrameworkNpgsql()
            .AddDbContext<DefaultDbContext>(options =>
            {
                options.UseNpgsql(configuration.GetConnectionString("SchedulerConnection"));
            });
}