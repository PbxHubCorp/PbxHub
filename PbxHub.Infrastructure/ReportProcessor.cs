using PbxHub.Portal.Features.Reporting;
using PbxHubApi.Database.Contexts.SqlServer;

namespace PbxHub.Infrastructure;

public class ReportProcessor : IReportProcessor
{
    private readonly SCdynePBXContext _context;

    public ReportProcessor(SCdynePBXContext context)
    {
        _context = context;
    }

    public Task GenerateReportAsync(ReportRequest request)
    {

        // pull data for report
        //cache datatable
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Generating report test again!");
        Console.ResetColor();
        return Task.CompletedTask;
    }
}