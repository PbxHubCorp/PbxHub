using PbxHub.Infrastructure.Hangfire;

namespace PbxHub.Infrastructure.Features.Reporting;

public interface IEmailReportJob : IJob
{
    Task InvokeAsync(Guid reportGuid);
}

public class EmailReportJob : IEmailReportJob
{
    //private readonly DbContext _reportingDbContext;
    //private readonly DbContext _reportManagerDbContext;

    public EmailReportJob()
    {
    }

    //[AutomaticRetry(Attempts = 3, DelaysInSeconds = new[]{300}, OnAttemptsExceeded = AttemptsExceededAction.Delete)]
    public async Task InvokeAsync(Guid reportGuid)
    {
        await Task.CompletedTask;
        
        var hasProcessed = false; // todo: create function or procedure in database ( look into if you can create them in EF as code-first)

        if (hasProcessed) return;

        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("Emailing job hit!");
        Console.ResetColor();
    }
}