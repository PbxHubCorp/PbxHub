using Hangfire;
using PbxHub.Portal;

namespace PbxHub.Hangfire.Server;

public class ReportScheduler : IReportScheduler
{
    public void DoWork()
    {
        BackgroundJob.Enqueue(() => Console.WriteLine("this is a test"));
    }
}