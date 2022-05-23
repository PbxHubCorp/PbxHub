namespace PbxHub.Portal.Features.Reporting;

public interface IReportProcessor
{

    Task GenerateReportAsync(ReportRequest request);
    
    Task EmailReportAsync(ReportRequest reportRequest);
    Task ExportReportToFolderAsync(ReportRequest reportRequest);
}