using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using PbxHub.Hangfire.Server;

// See https://aka.ms/new-console-template for more information
Console.WriteLine("Starting Hangfire Server");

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
    .ConfigureServices((context, services) => 
        services
            .RegisterHangfireServer(context.Configuration)
            .RegisterDbContext(context.Configuration)
            .RegisterServices(context.Configuration))
    .Build();

await host.RunAsync();
