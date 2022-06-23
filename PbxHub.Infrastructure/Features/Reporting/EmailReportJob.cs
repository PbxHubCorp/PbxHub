using Hangfire;
using Microsoft.EntityFrameworkCore;
using PbxHub.Infrastructure.Abstraction.Features.Reporting;
using PbxHub.Infrastructure.Hangfire;
using PbxHubApi.Common.ReportingModels;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Database.PbxModels;
using Serilog;

namespace PbxHub.Infrastructure.Features.Reporting;

public interface IEmailReportJob : IJob
{
    Task InvokeAsync(Guid reportGuid);
}

[DisableConcurrentExecution(30)]
[AutomaticRetry(Attempts = 5, DelaysInSeconds = new[]{120}, OnAttemptsExceeded = AttemptsExceededAction.Delete)]
public class EmailReportJob : JobBase, IEmailReportJob
{
    private readonly ILogger _logger;
    private readonly SCdynePBXContext _pbxContext;
    private readonly IReportManager _reportManager;

    public EmailReportJob(Serilog.ILogger logger, SCdynePBXContext pbxContext, IReportManager reportManager)
    {
        _logger = logger.ForContext<EmailReportJob>();
        _pbxContext = pbxContext;
        _reportManager = reportManager;
    }
    
    public async Task InvokeAsync(Guid reportGuid)
    {
        
        _logger.Information("Starting Email report job for {reportGuid}", reportGuid);

        var reportProcessing = new ReportProcessing { ReportGuid = reportGuid, Delivery = (int)Delivery.Email };

        try
        {
            // ensure reentrant that it hasnt been processed!
            var reportEntity = await _pbxContext.Reports.AsNoTracking()
                .FirstOrDefaultAsync(r => r.ReportGuid == reportGuid && r.IsDeleted != true);

            if (reportEntity == null)
            {
                _logger.Warning("Report not found or is deleted: {reportGuid}", reportGuid);
                return;
            }

            var reportDto = ReportDto.ToDto(reportEntity);

            if (reportDto.Delivery != Delivery.Email)
            {
                _logger.Warning("Report delivery is no longer Email: {reportGuid}", reportGuid);
                return;
            }
            
            var recipients = await (from r in _pbxContext.ReportEmailRecipients.AsNoTracking()
                    join user in _pbxContext.LoginUsers.AsNoTracking() on r.UserId equals user.UserId
                    where r.ReportGuid == reportGuid && r.IsArchived != true && user.Archive != true
                    select user.Email)
                .ToArrayAsync();

            var lastProcessed = await _pbxContext.ReportProcessing.AsNoTracking()
                .OrderByDescending(x => x.ProcessingDateTimeUtc)
                .FirstOrDefaultAsync(x => x.ReportGuid == reportGuid && x.Success == true && x.Delivery != (int)Delivery.Browser);

            if (lastProcessed == null || ReportUtilities.CanProcess(reportDto.Schedule, lastProcessed.ProcessingDateTimeUtc) || JobWasManuallyTriggered(reportGuid.ToString()))
            {
                var fileMetaData = await _reportManager.ExportReportToFileAsync(reportGuid);

                //email the file
                await _reportManager.EmailReportAsync(new EmailRequest(recipients, "Report Attached.", reportDto.ReportName), fileMetaData); //todo: use address provided from report (UI)
            

                await _pbxContext.ReportProcessing.AddAsync(reportProcessing);
                await _pbxContext.SaveChangesAsync();
                return;
            }

            _logger.Warning("Report not ready to process {reportGuid}", reportGuid);
        }
        catch (Exception e)
        {
            _logger.Error(e, "Failed to email report: {reportGuid}", reportGuid);
            reportProcessing.Success = false;
            await _pbxContext.ReportProcessing.AddAsync(reportProcessing);
            await _pbxContext.SaveChangesAsync();

            throw;
        }
    }
}