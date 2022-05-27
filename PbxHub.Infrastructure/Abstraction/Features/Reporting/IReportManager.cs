using System.Data;

namespace PbxHub.Infrastructure.Abstraction.Features.Reporting;

public interface IReportManager
{
    Task ProcessRequest(CreateReportRequest request);
    Task<DataTable> GetReportDataAsync();
}