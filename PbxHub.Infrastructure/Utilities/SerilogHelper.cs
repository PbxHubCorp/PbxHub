using System.Diagnostics;
using System.Reflection;
using Microsoft.Extensions.Configuration;
using Serilog;

namespace PbxHub.Infrastructure.Utilities;

public static class SerilogHelper
{
    public static ILogger CreateLogger(IConfiguration configuration)
    {
  
        var logConfig = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .WriteTo.Debug();

        var application = Assembly.GetEntryAssembly()?.ToString();

        logConfig
            .Enrich.FromLogContext()
            .Enrich.WithMachineName()
            .Enrich.WithThreadId()
            .Enrich.WithProcessName()
            .Enrich.WithProperty("Application", application ?? "n/a");

        Log.Logger = logConfig.CreateLogger();

        Log.Logger.Debug("Debug log level is enabled");
        Log.Logger.Information("Information log level is enabled");
        Log.Logger.Warning("Warning log level is enabled");
        Log.Logger.Error("Error log level is enabled");
        Log.Logger.Fatal("Fatal log level is enabled");
        
        Log.Logger.Information("Serilog configured for [{application}]", application);

        return Log.Logger;
    }
}