using System.Data;
using System.Net.Mime;
using System.Text.RegularExpressions;
using MailKit.Net.Smtp;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MimeKit;
using PbxHub.Infrastructure.Abstraction;
using PbxHub.Infrastructure.Abstraction.Features.Reporting;
using PbxHub.Infrastructure.Utilities;
using PbxHub.Shared;
using PbxHub.Shared.Utilities.Email;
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
    private readonly ReportingSettings _reportingSettings;
    private readonly SmtpConfig _smtp;

    public ReportManager(Serilog.ILogger logger, SCdynePBXContext pbxContext, IFileUtilityService fileUtility,
        IOptionsSnapshot<SmtpConfig> smtpConfigOptions, IOptionsSnapshot<ReportingSettings> reportingSettingsOptions)
    {
        _logger = logger.ForContext<ReportManager>();
        _pbxContext = pbxContext;
        _fileUtility = fileUtility;
        _smtp = smtpConfigOptions.Value;
        _reportingSettings = reportingSettingsOptions.Value;
    }
    
    public async Task<FileMetaData> ExportReportToFileAsync(Guid reportGuid)
    {
        _logger.Debug("Exporting report to file");

        var dataTable = await GetReportDataAsync(reportGuid);

        var report = await _pbxContext.Reports.AsNoTracking()
            .FirstOrDefaultAsync(x => x.ReportGuid == reportGuid && x.IsDeleted != true);
        
        var reportDto = ReportDto.ToDto(report); //let it throw exception if null

        byte[] bytes;

        const string regexCleanerPattern = @"[\s\W]+";
        //just want to make sure its safe for a filename - dont want silly exceptions
        var cleanReportName = Regex.Replace(input: reportDto.ReportName, pattern: regexCleanerPattern, replacement: "-");
        var fileName = $"{cleanReportName}_{DateTime.Now:yyyyddMM_THHmmss}";
        
        _logger.Information("Exporting data to file for report {reportGuid}", reportGuid);

        switch (reportDto.Type)
        {
            case ReportType.Excel:
                bytes = await _fileUtility.ExportToExcelAsync(dataTable);
                fileName += FileExtension.ExcelOpenXml;
                break;
            case ReportType.CSV:
                bytes = await _fileUtility.ExportToCsvAsync(dataTable);
                fileName += FileExtension.Csv;
                break;
            case ReportType.Graph:
                throw new NotImplementedException();
            default:
                throw new ArgumentOutOfRangeException();
        }

        if (bytes?.Length == 0) throw new ArgumentNullException("Empty file bytes");

        var reportFile = new ReportFile
            { Content = bytes, ContentType = MimeType.DefaultOrBinary, FileName = fileName, ReportGuid = reportGuid };

        await _pbxContext.ReportFiles.AddAsync(reportFile);
        await _pbxContext.SaveChangesAsync();
        
        return new FileMetaData { Bytes = reportFile.Content, FileName = reportFile.FileName, ContentType = reportFile.ContentType};
    }

    public async Task<DataTable> GetReportDataAsync(Guid reportGuid)
    {
        _logger.Information("Fetching report data for {reportGuid}", reportGuid);
        //here you would go get the report filters or pass guid to report factory that would create report

        //mockdata for now until there are some reports to pull or how to pull...
        await Task.CompletedTask;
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

    public async Task EmailReportAsync(EmailRequest request, FileMetaData fileMetaData)
    {
        _logger.Debug("Building email message for report");

        var message = new MimeMessage();
        
        message.From.Add(new MailboxAddress("Reporting", _reportingSettings.EmailSenderAddress));

        var recipientIndex = 1;
        foreach (var recipient in request.Recipients) //let it bubble up if null failure
        {
            message.To.Add(new MailboxAddress($"Recipient{recipientIndex}", recipient));    
            recipientIndex++;
        }

        message.Subject = request.Subject;

        var builder = new BodyBuilder
        {
            TextBody = request.MessageBody
        };
        
        builder.Attachments.Add(fileMetaData.FileName, fileMetaData.Bytes, MimeKit.ContentType.Parse(MediaTypeNames.Application.Octet));

        message.Body = builder.ToMessageBody();

        
        using var client = new SmtpClient();
                client.ServerCertificateValidationCallback = (s, c, h, e) => true;

        if (!string.IsNullOrEmpty(_smtp.SmtpPassword) && !string.IsNullOrEmpty(_smtp.SmtpUser))
        {
            _logger.Information("Authenticating smtp username and password");
            await client.AuthenticateAsync(_smtp.SmtpUser, _smtp.SmtpPassword);
        }

        _logger.Debug("Connecting to smtp {host}...", _smtp.SmtpHost);
        await client.ConnectAsync(_smtp.SmtpHost, 0, _smtp.UseSsl);
        
        _logger.Information("Sending Email...");

        await client.SendAsync(message);

        _logger.Information("Email sent!");

        _logger.Debug("Disconnecting smtp client...");

        await client.DisconnectAsync(true);
    }
}

public record EmailRequest(string[] Recipients, string MessageBody, string Subject = "Report", string? From = null);

public class Foo //todo: remove after testing
{
    public int CdrDetailId { get; set; }
    public int CdrId { get; set; }
    public int ParentCdrId { get; set; }
    public int QueueId { get; set; }
    public string SegmentStarted { get; set; }
}