using Microsoft.Extensions.DependencyInjection;
using PbxHub.Infrastructure.Reporting;
using PbxHub.Portal.Features.Reporting;

namespace PbxHub.Infrastructure;

public static class FeaturesInstaller
{
    public static IServiceCollection AddReportProcessing(this IServiceCollection services)
        => services.AddScoped<IReportProcessor, ReportProcessor>();
}