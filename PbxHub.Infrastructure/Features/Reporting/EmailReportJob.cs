using System.Net.Mime;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using PbxHub.Infrastructure.Abstraction.Features.Reporting;
using PbxHub.Infrastructure.Hangfire;
using PbxHub.Shared;
using PbxHub.Shared.Utilities.Email;
using PbxHubApi.Common.ReportingModels;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Database.PbxModels;
using ContentType = MimeKit.ContentType;

namespace PbxHub.Infrastructure.Features.Reporting;

public interface IEmailReportJob : IJob
{
    Task InvokeAsync(Guid reportGuid);
}

public class EmailReportJob : IEmailReportJob
{
    private readonly SCdynePBXContext _pbxContext;
    private readonly IReportManager _reportManager;
    private readonly IEmailService _emailService;

    public EmailReportJob(SCdynePBXContext pbxContext, IReportManager reportManager, IEmailService emailService)
    {
        _pbxContext = pbxContext;
        _reportManager = reportManager;
        _emailService = emailService;
    }

    //[AutomaticRetry(Attempts = 3, DelaysInSeconds = new[]{300}, OnAttemptsExceeded = AttemptsExceededAction.Delete)]
    public async Task InvokeAsync(Guid reportGuid)
    {
        var reportProcessing = new ReportProcessing { ReportGuid = reportGuid, Delivery = (int)Delivery.Email };
        try
        {
            var hasProcessed = false; // todo: create function or procedure in database ( look into if you can create them in EF as code-first)

            //var report = await _pbxContext.Reports.AsNoTracking()
            //    .FirstAsync(r => r.ReportGuid == reportGuid && r.IsDeleted == false);

            //var lastProcessed = await _pbxContext.ReportProcessing.AsNoTracking()
            //    .LastOrDefaultAsync(x => x.ReportGuid == reportGuid);

            if (hasProcessed) return;

            var fileMetaData = await _reportManager.ExportReportToFileAsync(reportGuid);

            //email the file here

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Emailing job hit!");
            Console.ResetColor();

            SendReport(fileMetaData);

            await PersistProcessing(reportProcessing);
        }
        catch (Exception e)
        {
            reportProcessing.Success = false;
            await PersistProcessing(reportProcessing);

            throw;
        }
    }

    private void SendReport(FileMetaData fileMetaData)
    {
        var message = new MimeMessage();
        message.From.Add (new MailboxAddress ("PbxReporting", "reporting@pbxhub.com"));
        message.To.Add (new MailboxAddress ("kevin", "ksurring@pbxhub.com"));
        message.Subject = "TEST";

        var builder = new BodyBuilder
        {
            TextBody = @"Testing testing email job!"
        };
        
        builder.Attachments.Add(fileMetaData.FileName, fileMetaData.Bytes, ContentType.Parse(MediaTypeNames.Application.Octet));

        // Now we just need to set the message body and we're done
        message.Body = builder.ToMessageBody();
        
        _emailService.Send(message);
    }

    private async Task PersistProcessing(ReportProcessing reportProcessing)
    {
        await _pbxContext.ReportProcessing.AddAsync(reportProcessing);
        await _pbxContext.SaveChangesAsync();
    }
}