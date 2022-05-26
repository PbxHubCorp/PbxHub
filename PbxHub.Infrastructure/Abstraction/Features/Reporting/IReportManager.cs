using System.Data;

namespace PbxHub.Infrastructure.Abstraction.Features.Reporting;

public interface IReportManager
{
    Task ProcessRequest(CreateReportRequest request);
    Task GenerateReportAsync(ReportRequest request);
    
    Task EmailReportAsync(EmailReportRequest request);
    Task ExportReportToFolderAsync(ReportRequest reportRequest);
    Task<DataTable> GetReportDataAsync();
}