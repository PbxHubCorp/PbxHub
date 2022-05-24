using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PbxHub.Infrastructure.Reporting;
using PbxHub.Portal.Features.Reporting;
using PbxHubApi.Database.Contexts.SqlServer;

namespace PbxHub.Infrastructure;

public static class ServiceCollectionExtensions
{

    public static IServiceCollection AddDatabases(this IServiceCollection services, IConfiguration configuration)
        => services.AddDbContext<SCdynePBXContext>(opt => opt.UseSqlServer(configuration.GetConnectionString("PBXDbConnection")));

    public static IServiceCollection AddReportProcessing(this IServiceCollection services)
        => services.AddScoped<IReportProcessor, ReportProcessor>();
}

