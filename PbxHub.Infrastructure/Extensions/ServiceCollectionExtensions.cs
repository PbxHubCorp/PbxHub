using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PbxHub.Infrastructure.Abstraction;
using PbxHub.Infrastructure.Abstraction.Features.Reporting;
using PbxHub.Infrastructure.Features.Reporting;
using PbxHub.Infrastructure.Utilities;
using PbxHub.Shared.Utilities.Email;
using PbxHubApi.Database.Contexts.SqlServer;

namespace PbxHub.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddScoped<IFileUtilityService, FileUtilityService>();

        return services;
    }

    public static void AddSerilogLogging(this IServiceCollection services, IConfiguration configuration)
    {
        var logger = SerilogHelper.CreateLogger(configuration);
        services.AddTransient(_ => logger);
    }

    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
        => services
            .AddDbContext<SCdynePBXContext>(opt =>
                opt.UseSqlServer(configuration.GetConnectionString("PBXDbConnection")));
}