using System.Data;

namespace PbxHub.Infrastructure.Abstraction;

public interface IFileUtilityService
{
    Task<byte[]> ExportToExcelAsync(DataTable dataTable, string sheetName = "Sheet1");

    Task<byte[]> ExportToCsvAsync(DataTable dataTable);
}