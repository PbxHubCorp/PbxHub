namespace PbxHub.Portal.Features.Reporting;

public interface IReportProcessor
{
    //Task EnqueueJobAsync(Guid jobGuid);
    Task GenerateReportAsync();
    //Task AddUpdateRecurringJobAsync(Guid jobGuid);
}