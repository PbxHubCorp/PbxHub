using System.Data;
using System.Net.Mime;
using DocumentFormat.OpenXml.Bibliography;
using MailKit;
using MailKit.Net.Smtp;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using MimeKit.Encodings;
using PbxHub.Infrastructure.Abstraction;
using PbxHub.Infrastructure.Abstraction.Features.Reporting;
using PbxHub.Infrastructure.Utilities;
using PbxHub.Shared;
using PbxHubApi.Common.ReportingModels;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Database.PbxModels;
using Serilog;

namespace PbxHub.Infrastructure.Features.Reporting;

public class ReportManager : IReportManager
{
    private readonly ILogger _logger;
    private readonly SCdynePBXContext _pbxContext;
    private readonly IFileUtilityService _fileUtility;

    public ReportManager(Serilog.ILogger logger, SCdynePBXContext pbxContext, IFileUtilityService fileUtility)
    {
        _logger = logger.ForContext<ReportManager>();
        _pbxContext = pbxContext;
        _fileUtility = fileUtility;
    }
    
    public async Task<FileMetaData> ExportReportToFileAsync(Guid reportGuid)
    {
        _logger.Debug("Exporting report to file");

        var dataTable = await GetReportDataAsync(reportGuid);

        var report = await _pbxContext.Reports.AsNoTracking()
            .FirstOrDefaultAsync(x => x.ReportGuid == reportGuid && x.IsDeleted != true);
        
        var reportDto = ReportDto.ToDto(report); //let it throw exception if null

        byte[] bytes;
        var fileName = $"{reportDto.ReportName.Trim().Replace(" ", "-")}{DateTime.Now:yyyyddMM_THHmmss}";
        var contentType = "application/octet-stream";

        _logger.Information("Exporting data to file for report {reportGuid}", reportGuid);

        switch (reportDto.Type)
        {
            case ReportType.Excel:
                bytes = await _fileUtility.ExportToExcelAsync(dataTable);
                fileName += ".xlsx";
                break;
            case ReportType.CSV:
                bytes = await _fileUtility.ExportToCsvAsync(dataTable);
                fileName += ".csv";
                contentType = "text/csv";
                break;
            case ReportType.Graph:
                throw new NotImplementedException();
            default:
                throw new ArgumentOutOfRangeException();
        }

        if (bytes.Length == 0)
        {
            throw new ArgumentNullException("Empty file bytes");
        }


        await _pbxContext.ReportFiles.AddAsync(new ReportFile
            { Content = bytes, ContentType = contentType, FileName = fileName, ReportGuid = reportGuid });
        await _pbxContext.SaveChangesAsync();
        
        return new FileMetaData { Bytes = bytes, FileName = fileName };
    }
    
    public async Task<DataTable> GetReportDataAsync(Guid reportGuid)
    {
        _logger.Information("Fetching report data for {reportGuid}", reportGuid);
        //here you would go get the report filters or pass guid to report factory that would create report

        //mockdata for now until there are some reports to pull or how to pull...
        var data = new Foo[]
        {
            new() { CdrDetailId = 101, CdrId = 2, ParentCdrId = 1, QueueId = 1, SegmentStarted = "6-2022" },
            new() { CdrDetailId = 102, CdrId = 4, ParentCdrId = 3, QueueId = 1, SegmentStarted = "6-2022" },
            new() { CdrDetailId = 103, CdrId = 6, ParentCdrId = 5, QueueId = 1, SegmentStarted = "7-2022" }
        };

        var dataTable = DataTableUtils.CreateDataTable(data);

        _logger.Debug("Returning datatable for report: {reportGuid}", reportGuid);

        return dataTable;
    }

    public async Task EmailReportAsync(FileMetaData fileMetaData)
    {
        _logger.Debug("Building email message for report");

        var message = new MimeMessage();
        
        message.From.Add(new MailboxAddress ("PbxHub Reporting", "pbxhub-reporting@cdyne.com"));
        message.To.Add (new MailboxAddress ("Kevin", "ksurring@cdyne.com"));
        message.Subject = "TEST";

        var builder = new BodyBuilder { TextBody = @"Testing testing email job!" };
        
        builder.Attachments.Add(fileMetaData.FileName, fileMetaData.Bytes, MimeKit.ContentType.Parse(MediaTypeNames.Application.Octet));

        message.Body = builder.ToMessageBody();

        using var client = new SmtpClient();

        client.ServerCertificateValidationCallback = (s, c, h, e) => true;

        _logger.Debug("Connecting to smtp...");
        await client.ConnectAsync("orf1svpex190.cdyne.net", 0, useSsl: false);
        
        _logger.Information("Sending Email...");

        await client.SendAsync(message);

        _logger.Information("Email sent!");

        _logger.Debug("Disconnecting smtp client...");

        await client.DisconnectAsync(true);
    }
}

public class Foo //todo: remove after testing
{
    public int CdrDetailId { get; set; }
    public int CdrId { get; set; }
    public int ParentCdrId { get; set; }
    public int QueueId { get; set; }
    public string SegmentStarted { get; set; }
}