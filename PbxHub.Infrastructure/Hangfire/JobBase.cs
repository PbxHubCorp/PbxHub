using Hangfire;

namespace PbxHub.Infrastructure.Hangfire;

public abstract class JobBase
{
    protected virtual bool JobWasManuallyTriggered(string recurringJobId)
    {
        //'Triggered using recurring job manager' -- Manually triggerd via UI
        //'Triggered by recurring job scheduler' -- using scheduler
        var recurringJob = JobStorage.Current.GetConnection().GetAllEntriesFromHash($"recurring-job:{recurringJobId}");
        
        var jobDetails = JobStorage.Current.GetMonitoringApi().JobDetails(recurringJob["LastJobId"]);
        return jobDetails != null && jobDetails.History.ToList().Any(x => x.Reason == "Triggered using recurring job manager");
    }
}