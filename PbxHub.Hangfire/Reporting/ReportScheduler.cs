using System.Diagnostics;
using Hangfire;
using PbxHub.Portal.Features.Reporting;

namespace PbxHub.Hangfire.Reporting;

public class ReportScheduler : IReportScheduler
{
    public Task AddRecurring()
    {
        RecurringJob.AddOrUpdate("job1-test", () => Debug.WriteLine("Minutely Job"), Cron.Minutely);
        return Task.CompletedTask;
    }
}