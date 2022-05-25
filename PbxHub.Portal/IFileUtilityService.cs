using System.Data;

namespace PbxHub.Portal;

public interface IFileUtilityService
{
    Task<byte[]> ExportToExcelAsync(DataTable dataTable, string sheetName = "Sheet1");
}