using System.Data;

namespace PbxHub.Infrastructure.Abstraction.Features.Reporting;

public interface IReportManager
{
    Task ScheduleReportAsync(ScheduleReportRequest request);
    Task<DataTable> GetReportDataAsync();
    Task GenerateReportNowAsync(BackgroundReportRequest request);
    Task DeleteReportJobAsync(Guid reportGuid);
}