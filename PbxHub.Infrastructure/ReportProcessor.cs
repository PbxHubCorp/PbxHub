using PbxHub.Portal.Features.Reporting;

namespace PbxHub.Infrastructure;

public class ReportProcessor : IReportProcessor
{
    public Task GenerateReportAsync()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Generating report test again!");
        Console.ResetColor();
        return Task.CompletedTask;
    }
}