using Hangfire;
using PbxHub.Portal.Features.Reporting;

namespace PbxHub.Infrastructure.Reporting;

public class ReportScheduler : IReportScheduler
{
    private readonly IBackgroundJobClient  _backgroundJobClient;

    public ReportScheduler(IBackgroundJobClient  backgroundJobClient)
    {
        _backgroundJobClient = backgroundJobClient;
    }

    public void Execute(Report report)
    {
        var _ = _backgroundJobClient.Schedule(() => Console.WriteLine("my first job"), TimeSpan.FromSeconds(2));
    }
}