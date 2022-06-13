using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using PbxHub.Hangfire.Server;
using PbxHub.Infrastructure.Abstraction;
using PbxHub.Infrastructure.Abstraction.Features.Reporting;
using PbxHub.Infrastructure.Extensions;
using PbxHub.Infrastructure.Features.Reporting;
using PbxHub.Infrastructure.Utilities;
using PbxHub.Shared.Utilities.Email;
using Serilog;

// See https://aka.ms/new-console-template for more information
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine(ConsoleArt.PbxHub);
Console.WriteLine(ConsoleArt.HangfireServer);
Console.ResetColor();
Console.WriteLine("Starting server...");

using IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((hostingContext, config) =>
    {
        var env = hostingContext.HostingEnvironment;
        config
            .AddEnvironmentVariables()
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            //.AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: false, reloadOnChange: true)
            .AddUserSecrets<Program>(optional: false);
    })
    .UseSerilog()
    .ConfigureServices((context, services) =>
    {
        var hangfirePersistence = context.Configuration.GetConnectionString("SchedulerConnection");
        services
            .AddHangfire(config =>
                config
                    .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
                    .UseColouredConsoleLogProvider()
                    .UseSimpleAssemblyNameTypeSerializer()
                    .UseRecommendedSerializerSettings()
                    .UsePostgreSqlStorage(hangfirePersistence)
                    .UseSerilogLogProvider())
            .AddHangfireServer()
            .AddEntityFrameworkNpgsql()
            .AddDbContext<DefaultDbContext>(options => options.UseNpgsql(hangfirePersistence));

        services.AddSerilogLogging(context.Configuration);
        services.AddPersistence(context.Configuration);
        services.AddScoped<IFileUtilityService, FileUtilityService>();
        services.AddScoped<IReportManager, ReportManager>();
        services.Configure<EmailSettings>(context.Configuration.GetSection("EmailSettings"))
                .AddScoped(x => x.GetRequiredService<IOptions<EmailSettings>>().Value)
                .AddScoped<IEmailService, EmailService>();

        #region Jobs
            services.AddScoped<IEmailReportJob, EmailReportJob>();
        #endregion

    })
    .Build();

await host.RunAsync();
