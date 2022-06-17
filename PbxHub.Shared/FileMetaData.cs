namespace PbxHub.Shared;

public class FileMetaData
{
    public string FileName { get; set; }
    public string ContentType { get; set; }
    public byte[] Bytes { get; set; }
}

/// <summary>
/// Not a complete list. Only relevant
/// </summary>
public static class MimeType
{
    public const string DefaultOrBinary = "application/octet-stream";
    public const string Csv = "text/csv";
    public const string Excel = "application/vnd.ms-excel";
    public const string ExcelOpenXml = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    public const string Pdf = "application/pdf";
    public const string Text = "text/plain";
}

public static class FileExtension
{
    public const string BinaryData = ".bin";
    public const string Csv = ".csv";
    public const string Excel = ".xls";
    public const string ExcelOpenXml = ".xlsx";
    public const string Pdf = ".pdf";
    public const string Text = ".txt";
}