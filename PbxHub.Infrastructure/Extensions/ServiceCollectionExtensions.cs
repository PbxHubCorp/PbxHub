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
        => services
            .AddScoped<IFileUtilityService, FileUtilityService>()
            .AddScoped<IReportManager, ReportManager>();

    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
        => services
            .AddDbContext<SCdynePBXContext>(opt =>
                opt.UseSqlServer(configuration.GetConnectionString("PBXDbConnection")));
    //.AddDbContext<ReportManagerDbContext>(opt =>
    //        opt.UseNpgsql(configuration.GetConnectionString("ReportManagerConnection"),
    //            b => b.MigrationsAssembly(typeof(ReportManagerDbContext).Assembly.FullName)), ServiceLifetime.Transient)
    //.AddScoped<IReportManagerDbContext, ReportManagerDbContext>(p => p.GetService<ReportManagerDbContext>());
}