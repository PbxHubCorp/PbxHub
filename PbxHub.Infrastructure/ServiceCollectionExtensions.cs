using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PbxHub.Infrastructure.FileIO;
using PbxHub.Infrastructure.Reporting;
using PbxHub.Portal;
using PbxHub.Portal.Features.Reporting;
using PbxHubApi.Database.Contexts.SqlServer;

namespace PbxHub.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        => services.AddFileServices();

    public static IServiceCollection AddDatabases(this IServiceCollection services, IConfiguration configuration)
        => services.AddDbContext<SCdynePBXContext>(opt => opt.UseSqlServer(configuration.GetConnectionString("PBXDbConnection")));

    public static IServiceCollection AddReportProcessing(this IServiceCollection services)
        => services.AddScoped<IReportProcessor, ReportProcessor>();

    public static IServiceCollection AddFileServices(this IServiceCollection services)
        => services.AddScoped<IFileUtilityService, FileUtilityService>();
}

