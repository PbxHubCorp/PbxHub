using System.Data;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using PbxHub.Infrastructure.Abstraction;
using PbxHub.Infrastructure.Abstraction.Features.Reporting;
using PbxHubApi.Common.ReportingModels;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Database.PbxModels;

namespace PbxHub.Infrastructure.Features.Reporting;

public class ReportManager : IReportManager
{
    private readonly SCdynePBXContext _pbxContext;
    private readonly IBackgroundJobClient _backgroundJobClient;

    private readonly IRecurringJobManager _recurringJobManager;

    private readonly IFileUtilityService _fileUtility;
    //private readonly IEmailService _emailService;

    public ReportManager(SCdynePBXContext pbxContext, IBackgroundJobClient backgroundJobClient,
        IRecurringJobManager recurringJobManager, IFileUtilityService fileUtility)
    {
        _pbxContext = pbxContext;
        _backgroundJobClient = backgroundJobClient;
        _recurringJobManager = recurringJobManager;
        _fileUtility = fileUtility;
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

    public async Task<byte[]> ExportReportToFileAsync(Guid reportGuid)
    {
        //mockdata for now until there are some reports to pull or how to pull...
        var queueCdrs = new Foo[]
        {
            new() { CdrDetailId = 101, CdrId = 2, ParentCdrId = 1, QueueId = 1, SegmentStarted = "6-2022" },
            new() { CdrDetailId = 102, CdrId = 4, ParentCdrId = 3, QueueId = 1, SegmentStarted = "6-2022" },
            new() { CdrDetailId = 103, CdrId = 6, ParentCdrId = 5, QueueId = 1, SegmentStarted = "7-2022" }
        };

        //var report = await _pbxContext.Reports.AsNoTracking()
        //    .FirstAsync(x => x.ReportGuid == reportGuid);

        //var reportDto = ReportDto.ToDto(report);

        //var queues = await _pbxContext.Pbxqueues.AsNoTracking()
        //    .Where(x => x.ClientId == reportDto.ClientId)
        //    .ToListAsync();

        //var bom = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        //var rangeEnd = bom.AddMonths(1);

        //var queueCdrs = await _pbxContext.CdrDetails.AsNoTracking()
        //    .Where(cdrd =>
        //        queues.Any(q =>
        //            q.QueueId == cdrd.QueueId && cdrd.SegmentStarted >= bom && cdrd.SegmentStarted < rangeEnd) &&
        //        cdrd.ParentCdrId == null && cdrd.QueueId != null
        //        && cdrd.SegmentStarted.HasValue)
        //    .Select(x => new { x.CdrDetailId, x.CdrId, x.ParentCdrId, x.QueueId, SegmentStarted = x.SegmentStarted.Value })
        //    .Select(x => new { x.CdrDetailId, x.CdrId, x.ParentCdrId, x.QueueId, SegmentStarted = $"{x.SegmentStarted.Month:MMM}-{x.SegmentStarted.Year}" })
        //    .ToListAsync();

        var fileName = $"test-foo{DateTime.Now:yyyyddMM_THHmmss}.xlsx";
        var contentType = "application/octet-stream";


        var dataTable = DataTableUtils.CreateDataTable(queueCdrs); //so i will convert this with excelservice and convert to bytes, then return
        var bytes = await _fileUtility.ExportToExcelAsync(dataTable); //where do i cache this?????
        
        _pbxContext.ReportFiles.Add(new ReportFile()
        { Content = bytes, ContentType = contentType, FileName = fileName, ReportGuid = reportGuid });
        await _pbxContext.SaveChangesAsync();
        
        return bytes;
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

    public Task GenerateReportNowAsync(BackgroundReportRequest request)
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

        return Task.CompletedTask;
    }

    public Task DeleteReportJobAsync(Guid reportGuid)
    {
        _recurringJobManager.RemoveIfExists(reportGuid.ToString());
        return Task.CompletedTask;
    }
}

public static class DataTableUtils
{
    public static DataTable CreateDataTable<T>(IEnumerable<T> entities)
    {
        var dt = new DataTable();

        //creating columns
        foreach (var prop in typeof(T).GetProperties())
        {
            dt.Columns.Add(prop.Name, prop.PropertyType);
        }

        //creating rows
        foreach (var entity in entities)
        {
            var values = GetObjectValues(entity);
            dt.Rows.Add(values);
        }


        return dt;
    }

    public static object[] GetObjectValues<T>(T entity)
    {
        var values = new List<object>();
        foreach (var prop in typeof(T).GetProperties())
        {
            values.Add(prop.GetValue(entity));
        }

        return values.ToArray();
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