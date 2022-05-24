namespace PbxHub.Portal.Features.Reporting;

public interface IReportProcessor
{

    Task GenerateReportAsync(ReportRequest request);
    
    Task EmailReportAsync(EmailReportRequest request);
    Task ExportReportToFolderAsync(ReportRequest reportRequest);
}