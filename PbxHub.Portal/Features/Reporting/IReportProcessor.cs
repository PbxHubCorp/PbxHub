namespace PbxHub.Portal.Features.Reporting;

public interface IReportProcessor
{
    //Task EnqueueJobAsync(Guid jobGuid);
    Task GenerateReportAsync(ReportRequest request);
    //Task AddUpdateRecurringJobAsync(Guid jobGuid);
    Task EmailReportAsync(ReportRequest reportRequest);
    Task ExportReportToFolderAsync(ReportRequest reportRequest);
}