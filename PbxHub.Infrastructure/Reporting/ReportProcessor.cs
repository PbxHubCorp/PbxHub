using Microsoft.Extensions.DependencyInjection;
using PbxHub.Portal.Features.Reporting;

namespace PbxHub.Infrastructure.Reporting;

public class ReportProcessor : IReportProcessor
{

    public ReportProcessor()
    {
    }

    public Task GenerateReportAsync(ReportRequest request)
    {
        // pull data for report
        //cache datatable
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Running report in background");
        Console.ResetColor();
        return Task.CompletedTask;
    }

    public Task EmailReportAsync(ReportRequest reportRequest)
    {
        // pull data for report
        //cache datatable
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("Emailing report!");
        Console.ResetColor();
        return Task.CompletedTask;
    }

    public Task ExportReportToFolderAsync(ReportRequest reportRequest)
    {
        // pull data for report
        //cache datatable
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("Exporting report to folder!");
        Console.ResetColor();
        return Task.CompletedTask;
    }
}
