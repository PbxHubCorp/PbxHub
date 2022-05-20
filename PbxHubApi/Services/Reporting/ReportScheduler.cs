using System;
using System.Threading.Tasks;
using Hangfire;
using Hangfire.Common;

namespace PbxHubApi.Services.Reporting;

public interface IReportScheduler
{
    public IBackgroundJobClient BackgroundJobClient { get; }
    public IRecurringJobManager RecurringJobManager { get; }
    //Task EnqueueJobAsync(Guid jobGuid);
    Task GenerateReportAsync();
    //Task AddUpdateRecurringJobAsync(Guid jobGuid);

}

public class ReportScheduler : IReportScheduler
{
    public IBackgroundJobClient BackgroundJobClient { get; }

    public IRecurringJobManager RecurringJobManager { get; }

    public ReportScheduler(IBackgroundJobClient  backgroundJobClient, IRecurringJobManager recurringJobManager)
    {
        BackgroundJobClient = backgroundJobClient;
        RecurringJobManager = recurringJobManager;
    }

    public Task GenerateReportAsync()
    {

        return Task.CompletedTask;
    }
    //public Task EnqueueJobAsync(Guid jobGuid)
    //{
    //    var job = new BackgroundReportJob();
    //    var jobId = _backgroundJobClient.Enqueue(() => job.ExecuteAsync(new Guid()));
    //    return Task.CompletedTask;
    //}

    //public Task AddUpdateRecurringJobAsync(Guid jobGuid)
    //{
        
    //    _recurringJobManager.AddOrUpdate(jobGuid, Job.FromExpression(() => ), );
    //}
}

public interface IPbxHubJobAsync
{
    Task ExecuteAsync(string jobName);
    Task ExecuteAsync(Guid jobGuid);
}

public class BackgroundReportJob : IPbxHubJobAsync
{
    public BackgroundReportJob()
    {
        
    }
    public Task ExecuteAsync(string jobName)
    {
        throw new NotImplementedException();
    }
    public Task ExecuteAsync(Guid jobGuid)
    {
        throw new NotImplementedException();
    }
}