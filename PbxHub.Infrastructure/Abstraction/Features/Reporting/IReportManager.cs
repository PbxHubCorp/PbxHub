using System.Data;
using PbxHub.Shared;

namespace PbxHub.Infrastructure.Abstraction.Features.Reporting;

public interface IReportManager
{
    Task<DataTable> GetReportDataAsync(Guid reportGuid);
    Task<FileMetaData> ExportReportToFileAsync(Guid reportGuid);

    Task EmailReportAsync(FileMetaData fileMetaData);
}