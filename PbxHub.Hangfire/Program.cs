using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PbxHub.Hangfire;

// See https://aka.ms/new-console-template for more information
Console.WriteLine("Starting Hangfire Server");

IHostBuilder builder = Host.CreateDefaultBuilder(args);

builder.ConfigureAppConfiguration((hostingContext, config) =>
{
    var env = hostingContext.HostingEnvironment;

    config
        .AddEnvironmentVariables()
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        //.AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: false, reloadOnChange: true)
        .AddUserSecrets<Program>(optional: false);
});

builder.ConfigureServices((context, collection)
    => collection
        .InstallAppServices(context.Configuration)
        .InstallDbContexts(context.Configuration)
        .BuildServiceProvider());

builder.Build().Run();
