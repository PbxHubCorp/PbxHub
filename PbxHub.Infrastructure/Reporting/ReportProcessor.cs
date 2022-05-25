
using System.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MimeKit;
using MimeKit.Text;
using Npgsql;
using PbxHub.Portal.Features.Reporting;
using PbxHub.Shared.Utilities.Email;
using PbxHubApi.Database.Contexts.SqlServer;

namespace PbxHub.Infrastructure.Reporting;

public class ReportProcessor : IReportProcessor
{
    //private readonly IEmailService _emailService;

    public ReportProcessor()
    {
        //_emailService = emailService;
    }

    public Task GenerateReportAsync(ReportRequest request)
    {
        // pull data for report
        //cache datatable
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Running report in background");
        Console.ResetColor();
        //notify UI that it's done
        return Task.CompletedTask;
    }

    public async Task EmailReportAsync(EmailReportRequest request)
    {
        Console.ForegroundColor = ConsoleColor.Blue;

        var dt = await GetReportDataAsync();

        foreach (DataColumn dataColumn in dt.Columns)
        {
            Console.WriteLine($"{dataColumn.ColumnName}");
        }
        //var file = GetFile();
        
        //need some data (ienumerable<T>, datatable?) what am i getting back

        //var email = new MimeMessage()
        //{
        //    From = { new MailboxAddress("PbxHub Reporting", "reporting@pbxhub.com") },
        //    To = { new MailboxAddress("TODO", "todo@pbxhub.com") },
        //    Subject = "Report Name here"
        //};

        //var builder = new BodyBuilder();
        //builder.TextBody = "Report attached";


        //var file = await _someFileService.ExportToFilAsync();
        //byte[] fileBytes;

        //await using (MemoryStream memoryStream = new MemoryStream())
        //{
        //    await file.CopyToAsync(memoryStream);
        //    builder.Attachments.Add(file.FileName, memoryStream.ToArray());
        //    //builder.Attachments.Add(ContentType.Parse());
        //}

        //email.Body = builder.ToMessageBody();

        //_emailService.Send(email);

        // pull data for report
        //cache datatable
        
        Console.WriteLine("Emailing report!");
        Console.ResetColor();
        
    }

    public Task ExportReportToFolderAsync(ReportRequest reportRequest)
    {
        // pull data for report
        //cache datatable
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("Exporting report to folder!");
        Console.ResetColor();
        return Task.CompletedTask;
    }

    private async Task<DataTable> GetReportDataAsync()
    {
        
        var cs = "Host=postgresdev;Username=ksurring;Password=todo;Database=cdynepbx";

        await using var con = new NpgsqlConnection(cs);
        con.Open();

        var sql = "SELECT cdrid, channelid FROM cdr.callrecord LIMIT 5;";
        await using var cmd = new NpgsqlCommand(sql, con);
        await using NpgsqlDataReader reader = cmd.ExecuteReader();

        var dataTable = new DataTable();
        dataTable.Load(reader);

        await con.CloseAsync();
        
        return dataTable;
    }
}

