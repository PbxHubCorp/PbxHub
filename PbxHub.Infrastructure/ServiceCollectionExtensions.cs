using Microsoft.Extensions.DependencyInjection;
using PbxHub.Infrastructure.Reporting;
using PbxHub.Portal.Features.Reporting;

namespace PbxHub.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static void AddReporting(this IServiceCollection services)
    {
        services.AddScoped<IReportScheduler, ReportScheduler>();
    }
}