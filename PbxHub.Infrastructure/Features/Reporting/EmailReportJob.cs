using Microsoft.EntityFrameworkCore;
using PbxHub.Infrastructure.Hangfire;
using PbxHubApi.Common.ReportingModels;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Database.PbxModels;

namespace PbxHub.Infrastructure.Features.Reporting;

public interface IEmailReportJob : IJob
{
    Task InvokeAsync(Guid reportGuid);
}

public class EmailReportJob : IEmailReportJob
{
    private readonly SCdynePBXContext _pbxContext;

    public EmailReportJob(SCdynePBXContext pbxContext)
    {
        _pbxContext = pbxContext;
    }

    //[AutomaticRetry(Attempts = 3, DelaysInSeconds = new[]{300}, OnAttemptsExceeded = AttemptsExceededAction.Delete)]
    public async Task InvokeAsync(Guid reportGuid)
    {
        await Task.CompletedTask;
        var reportProcessing = new ReportProcessing { ReportGuid = reportGuid, Delivery = (int)Delivery.Email };
        try
        {
            var hasProcessed = false; // todo: create function or procedure in database ( look into if you can create them in EF as code-first)

            //var report = await _pbxContext.Reports.AsNoTracking()
            //    .FirstAsync(r => r.ReportGuid == reportGuid && r.IsDeleted == false);

            //var lastProcessed = await _pbxContext.ReportProcessing.AsNoTracking()
            //    .LastOrDefaultAsync(x => x.ReportGuid == reportGuid);

            if (hasProcessed) return;

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Emailing job hit!");
            Console.ResetColor();


            await _pbxContext.ReportProcessing.AddAsync(reportProcessing);
            await _pbxContext.SaveChangesAsync();

        }
        catch (Exception e)
        {
            reportProcessing.Success = false;
            await _pbxContext.ReportProcessing.AddAsync(reportProcessing);
            await _pbxContext.SaveChangesAsync();

            throw;
        }
    }
}