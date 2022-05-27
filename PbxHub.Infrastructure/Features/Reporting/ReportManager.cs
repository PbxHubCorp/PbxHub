using System.Data;
using Hangfire;
using Npgsql;
using PbxHub.Infrastructure.Abstraction.Features.Reporting;
using PbxHubApi.Common.ReportingModels;

namespace PbxHub.Infrastructure.Features.Reporting;

public class ReportManager : IReportManager
{
    private readonly IBackgroundJobClient _backgroundJobClient;

    private readonly IRecurringJobManager _recurringJobManager;
    //private readonly IEmailService _emailService;

    public ReportManager(IBackgroundJobClient backgroundJobClient, IRecurringJobManager recurringJobManager)
    {
        _backgroundJobClient = backgroundJobClient;
        _recurringJobManager = recurringJobManager;
        //_emailService = emailService;
    }

    public async Task ProcessRequest(CreateReportRequest request)
    {
        await Task.CompletedTask;


        //_backgroundJobClient.Schedule<IReportingJobCarrier>(j => j.EmailReport(), TimeSpan.FromSeconds(30));

        //var bytes = await GetReportAsFile(reportDto.ReportId); // todo: just for testing
        //var x = reportDto.Delivery switch
        //{
        //    Delivery.Email => throw new NotImplementedException(),
        //    Delivery.Folder => throw new NotImplementedException(),
        //    Delivery.Browser => throw new NotImplementedException(),
        //    _ => throw new ArgumentOutOfRangeException()
        //};
        var isRecurring = request.ReportDto.Schedule != Schedule.Once;

        var cronExpression = request.ReportDto.Schedule.ToCron(request.ReportDto.Time.AddSeconds(60));

        //generate report if it's not already in cache

        switch (request.ReportDto.Delivery)
        {
            case Delivery.Email:

                if (!isRecurring)
                {
                    var uUid = _backgroundJobClient.Enqueue<IEmailReportJob>(x => x.InvokeAsync(request.ReportGuid));

                    return;
                }

                _recurringJobManager.AddOrUpdate<IEmailReportJob>(request.ReportGuid.ToString(),
                    x => x.InvokeAsync(request.ReportGuid), cronExpression);

                break;
            case Delivery.Folder:
            case Delivery.Browser:
                throw new NotImplementedException();
            default:
                throw new ArgumentOutOfRangeException();
        }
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

    public async Task<DataTable> GetReportDataAsync()
    {
        var cs = "Host=postgresdev;Username=ksurring;Password=]gP8({?j=4KgK^B%;Database=cdynepbx";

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