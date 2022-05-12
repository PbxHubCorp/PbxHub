using Hangfire;

namespace PbxHub.Scheduler;

public static class AppInstaller
{
    public static IServiceCollection RegisterAppServices(this IServiceCollection services, IConfiguration configuration)
    {
        // register services here
        return services;
    }
}