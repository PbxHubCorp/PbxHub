using System;
using Hangfire;

namespace PbxHubApi.Services.Reporting;

public interface IReportScheduler
{
    void Execute();
}

public class ReportScheduler : IReportScheduler
{
    private readonly IBackgroundJobClient  _backgroundJobClient;

    public ReportScheduler(IBackgroundJobClient  backgroundJobClient)
    {
        _backgroundJobClient = backgroundJobClient;
    }

    public void Execute()
    {
        var _ = _backgroundJobClient.Schedule(() => Console.WriteLine("my first job"), TimeSpan.FromSeconds(2));
    }
}

public interface IScheduledReport
{
}

public class ScheduledReport : IScheduledReport
{
}