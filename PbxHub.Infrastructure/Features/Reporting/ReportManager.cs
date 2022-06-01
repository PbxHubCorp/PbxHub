using System.Data;
using Hangfire;
using Npgsql;
using PbxHub.Infrastructure.Abstraction.Features.Reporting;
using PbxHubApi.Common.ReportingModels;
using PbxHubApi.Database.Contexts.SqlServer;

namespace PbxHub.Infrastructure.Features.Reporting;

public class ReportManager : IReportManager
{
    private readonly SCdynePBXContext _pbxContext;
    private readonly IBackgroundJobClient _backgroundJobClient;

    private readonly IRecurringJobManager _recurringJobManager;
    //private readonly IEmailService _emailService;

    public ReportManager(SCdynePBXContext pbxContext, IBackgroundJobClient backgroundJobClient,
        IRecurringJobManager recurringJobManager)
    {
        _pbxContext = pbxContext;
        _backgroundJobClient = backgroundJobClient;
        _recurringJobManager = recurringJobManager;
        //_emailService = emailService;
    }

    public async Task ScheduleReportAsync(ScheduleReportRequest request)
    {
        await Task.CompletedTask;

        var cronExpression = request.ReportDto.Schedule.ToCron(request.ReportDto.Time.AddSeconds(60));// TODO: may need to add time to UI so can determine whether to run now + schedule or on schedule

        switch (request.ReportDto.Delivery)
        {
            case Delivery.Email:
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

    public async Task GenerateReportNowAsync(BackgroundReportRequest request)
    {
        //generate report if it's not already in cache

        switch (request.ReportDto.Delivery)
        {
            case Delivery.Email:
                _backgroundJobClient.Enqueue<IEmailReportJob>(x => x.InvokeAsync(request.ReportGuid)); //persist the uUid into the report-processing
                break;
            case Delivery.Folder:
            case Delivery.Browser:
                throw new NotImplementedException();
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
}