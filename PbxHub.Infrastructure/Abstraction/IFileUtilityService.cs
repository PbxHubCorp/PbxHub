using System.Data;

namespace PbxHub.Infrastructure.Abstraction;

public interface IFileUtilityService
{
    Task<byte[]> ExportToExcelAsync(DataTable dataTable, string sheetName = "Sheet1");
}