using System.Data;
using ClosedXML.Excel;
using PbxHub.Portal;

namespace PbxHub.Infrastructure.FileIO;

public class FileUtilityService : IFileUtilityService
{
    public async Task<byte[]> ExportToExcelAsync(DataTable dataTable, string sheetName = "Sheet1")
    {
        await using var ms = new MemoryStream();

        using var workbook = new XLWorkbook();
        workbook.AddWorksheet(dataTable, sheetName);
        workbook.SaveAs(ms);

        return ms.ToArray();
    }
}
