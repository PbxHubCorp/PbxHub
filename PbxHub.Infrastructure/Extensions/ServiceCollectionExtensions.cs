using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PbxHub.Infrastructure.Abstraction;
using PbxHub.Infrastructure.Abstraction.Features.Reporting;
using PbxHub.Infrastructure.Features.Reporting;
using PbxHub.Infrastructure.Utilities;
using PbxHubApi.Database.Contexts.SqlServer;

namespace PbxHub.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        => services.AddFileServices();

    public static IServiceCollection AddDatabases(this IServiceCollection services, IConfiguration configuration)
        => services.AddDbContext<SCdynePBXContext>(opt => opt.UseSqlServer(configuration.GetConnectionString("PBXDbConnection")));

    public static IServiceCollection AddReportProcessing(this IServiceCollection services)
        => services.AddScoped<IReportManager, ReportManager>();

    public static IServiceCollection AddFileServices(this IServiceCollection services)
        => services.AddScoped<IFileUtilityService, FileUtilityService>();
}