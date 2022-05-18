using System.Diagnostics;
using Hangfire;
using PbxHub.Portal.Features.Reporting;

namespace PbxHub.Hangfire.Reporting;

public class ReportScheduler : IReportScheduler
{
    public Task AddRecurring()
    {
        RecurringJob.AddOrUpdate(() => Debug.WriteLine("Minutely Job"), Cron.Minutely);
        return Task.CompletedTask;
    }
}