using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PbxHub.Infrastructure.Extensions;
using PbxHub.Infrastructure.Features.Reporting;

namespace PbxHub.Hangfire.Server;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// used to keep program file simple. Register IoC services here
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configuration"></param>
    /// <returns></returns>
    internal static IServiceCollection RegisterDependencies(this IServiceCollection services, IConfiguration configuration)
        => services
            .AddDatabases(configuration)
            .AddScoped<IReportingJobCarrier, ReportingJobCarrier>();
}