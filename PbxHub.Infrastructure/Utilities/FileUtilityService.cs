using System.Data;
using System.Globalization;
using ClosedXML.Excel;
using CsvHelper;
using PbxHub.Infrastructure.Abstraction;

namespace PbxHub.Infrastructure.Utilities;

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

    public async Task<byte[]> ExportToCsvAsync(DataTable dataTable)
    {
        await using var stream = new MemoryStream();
        await using var writer = new StreamWriter(stream);
        await using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

        foreach (DataColumn col in dataTable.Columns)
        {
            csv.WriteField(col.ColumnName);
        }
        
        await csv.NextRecordAsync();

        foreach (DataRow dataRow in dataTable.Rows)
        {
            foreach (var field in dataRow.ItemArray)
            {
                csv.WriteField(field);
            }

            await csv.NextRecordAsync();
        }

        await writer.FlushAsync();

        return stream.ToArray();
    }
}
