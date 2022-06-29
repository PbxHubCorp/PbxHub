using System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Hangfire;
using PbxHub.Infrastructure.Features.Reporting;
using PbxHub.Shared;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Common.ReportingModels;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Database.PbxModels;
using Serilog;

namespace PbxHubApi.Services.Reporting
{
    public interface IReportsService
    {
        Task<(List<ReportDto>, int)> GetReportsByClientId(int clientId, int pageNumber, int pageSize, string searchText);
        Task<ReportDto> CreateReport(int clientId, ReportDto reportDto, List<int> emailRecipientUserIds);
        Task<ReportDto> GetReportById(int reportId);
        Task<ReportDto> UpdateReport(int reportId, ReportDto reportDto, List<int> emailRecipientUserIds);
        Task<bool> DeleteReport(int reportId);
        Task<bool> ReportExistsById(int reportId);
        Task<Response<PagedList<ReportFileInfo>>> GetReportFilesAsync(Guid reportGuid, ListParameters listParameters);
        Task<Response<FileMetaData>> DownloadReportAsync(Guid reportGuid);
        Task<Response> TriggerReportAsync(Guid reportGuid);
        Task<Response<List<int>>> GetEmailRecipientUserIds(Guid reportGuid);
    }

    public class ReportsService : IReportsService
    {
        private readonly SCdynePBXContext _context;
        private readonly IRecurringJobManager _recurringJobManager;
        private readonly ILogger _logger;

        public ReportsService(SCdynePBXContext context, ILogger logger, IRecurringJobManager recurringJobManager)
        {
            _context = context;
            _recurringJobManager = recurringJobManager;
            _logger = logger.ForContext<ReportsService>();
        }

        public async Task<(List<ReportDto>, int)> GetReportsByClientId(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var ret = new List<ReportDto>();

            var reportIdList = await _context.Reports
                .AsNoTracking()
                .Where(x => (x.ClientId == clientId)
                    && (string.IsNullOrEmpty(searchText) || x.Name.ToLower().Contains(searchText.ToLower()))
                    && x.IsDeleted != true)
                .Select(x => x.Id)
                .ToListAsync();

            int totalCount = reportIdList.Count;

            if (pageSize > 0)
            {
                reportIdList = reportIdList
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            if (reportIdList.Count > 0)
            {
                foreach (var x in reportIdList)
                {
                    var report = await GetReportById(x); // TODO: fix this ...foreach after EF, to make more EF calls??
                    ret.Add(report);
                }
            }

            return (ret, totalCount);
        }

        public async Task<ReportDto> CreateReport(int clientId, ReportDto reportDto, List<int> emailRecipientUserIds)
        {
            try
            {
                var report = ReportDto.CreateReport(reportDto);

                _context.Reports.Add(report);

                if (reportDto.Delivery == Delivery.Email && emailRecipientUserIds.Any())
                {
                    var reportEmailRecipients = emailRecipientUserIds.Select(id => new ReportEmailRecipient()
                    {
                        ReportGuid = report.ReportGuid,
                        UserId = id
                    });

                    await _context.ReportEmailRecipients.AddRangeAsync(reportEmailRecipients);
                }

                await _context.SaveChangesAsync();

                if (reportDto.Schedule == Schedule.Once)
                {
                    await EnqueueReportAsync(report.ReportGuid, reportDto);
                }
                else
                {
                    await ScheduleReportAsync(report.ReportGuid, reportDto);    
                }

                return await GetReportById(report.Id);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
            catch (Exception e)
            {
                return null;
            }
        }

        
        public async Task<ReportDto> GetReportById(int reportId)
        {
            var reportDto = new ReportDto();

            reportDto.ReportId = reportId;

            var report = await _context.Reports
                .AsNoTracking()
                .Where(x => (x.Id == reportId) && (x.IsDeleted != true))
                .FirstOrDefaultAsync();
            
            if (report == null)
            {
                return null;
            }
            
            reportDto = ReportDto.ToDto(report);

            var filterName = await _context.Filters
                .AsNoTracking()
                .Where(x => x.FilterId == report.FilterId)
                .Select(x => x.Name)
                .FirstOrDefaultAsync();

            reportDto.FilterName = filterName;

            return reportDto;
        }

        public async Task<ReportDto> UpdateReport(int reportId, ReportDto reportDto, List<int> emailRecipientUserIds)
        {
            try
            {
                var report = await _context.Reports
                    .AsNoTracking()
                    .Where(x => (x.Id == reportId) && (x.IsDeleted != true))
                    .FirstOrDefaultAsync();

                if (report?.Schedule != (int)reportDto.Schedule)
                {
                    if (reportDto.Schedule == Schedule.Once)
                    {
                        //remove recurring schedule && enqueue one time run
                        RecurringJob.RemoveIfExists(report.ReportGuid.ToString());
                        await EnqueueReportAsync(report.ReportGuid, reportDto);
                    }
                    else
                    {
                        await ScheduleReportAsync(report.ReportGuid, reportDto);
                    }
                }

                ReportDto.Merge(reportDto, ref report);

                _context.Entry(report).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                if (reportDto.Delivery == Delivery.Email && emailRecipientUserIds.Any())
                {
                    //archive any no longer in the list
                    await _context.ReportEmailRecipients
                        .Where(x => x.ReportGuid == reportDto.ReportGuid
                                    && x.IsArchived == false
                                    && !emailRecipientUserIds.Any(id => id == x.UserId))
                        .ForEachAsync(x => x.IsArchived = true);

                    //un-archive any that are back in request that are archived in db
                    await _context.ReportEmailRecipients
                        .Where(db => db.ReportGuid == reportDto.ReportGuid
                                    && emailRecipientUserIds.Any(id => id == db.UserId)
                                    && db.IsArchived == true)
                        .ForEachAsync(x => x.IsArchived = false);

                    //add any new
                    var addRecipients = emailRecipientUserIds
                        .Where(id => !_context.ReportEmailRecipients.AsNoTracking().Any(x => x.UserId == id))
                        .Select(id => new ReportEmailRecipient
                        {
                            ReportGuid = report.ReportGuid,
                            UserId = id
                        });
                    
                    await _context.ReportEmailRecipients.AddRangeAsync(addRecipients);
                    await _context.SaveChangesAsync();
                }

                

                return await GetReportById(report.Id);
            }
            catch (Exception e)
            {
                _logger.Error(e, "An error occurred trying to update report {reportGuid}", reportDto.ReportGuid);
                return null;
            }
        }

        public async Task<bool> DeleteReport(int reportId)
        {
            try
            {
                var report = await _context.Reports
                    .Where(x => x.Id == reportId)
                    .FirstOrDefaultAsync();

                if (report == null)
                {
                    return false;
                }

                report.IsDeleted = true;

                RecurringJob.RemoveIfExists(report.ReportGuid.ToString());

                _context.Entry(report).State = EntityState.Modified;

                await _context.SaveChangesAsync();

                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

        public async Task<bool> ReportExistsById(int reportId)
        {
            return await _context.Reports
                .AnyAsync(x => (x.Id == reportId && x.IsDeleted != true));
        }

        public async Task<Response<PagedList<ReportFileInfo>>> GetReportFilesAsync(Guid reportGuid, ListParameters listParameters)
        {
            try
            {
                var skip = (listParameters.PageNumber - 1) * listParameters.PageSize;
                
                var reportFiles = await (from file in _context.ReportFiles.AsNoTracking()
                    join report in _context.Reports.AsNoTracking() on file.ReportGuid equals report.ReportGuid
                    where report.ReportGuid == reportGuid && (report.IsDeleted == null || report.IsDeleted == false) &&
                          (string.IsNullOrEmpty(listParameters.SearchText) || report.Name == listParameters.SearchText)
                    select new ReportFileInfo()
                    {
                        ReportId = report.Id, ReportGuid = report.ReportGuid, ReportName = report.Name,
                        FileName = file.FileName, CreateDateTimeUtc = file.CreateDateTimeUtc
                    })
                    .OrderByDescending(r => r.CreateDateTimeUtc)
                    .ToListAsync();

                var totalItems = reportFiles.Count;

                var items = reportFiles
                    .Skip(skip)
                    .Take(listParameters.PageSize)
                    .ToList();

                var response = new PagedList<ReportFileInfo>() { Items = items, TotalItems = totalItems };
                return Response<PagedList<ReportFileInfo>>.Success(response);
        
            }
            catch (Exception e)
            {
                _logger.Error(e, "Failed to fetch report files for report: {reportGuid}", reportGuid);
                return Response<PagedList<ReportFileInfo>>.Failed("Failed to fetch report files");
            }
        }

        public async Task<Response<FileMetaData>> DownloadReportAsync(Guid reportGuid)
        {
            try
            {
                var reportFile = await _context.ReportFiles.AsNoTracking()
                    .FirstAsync(x => x.ReportGuid == reportGuid && x.CreateDateTimeUtc >= DateTime.UtcNow.AddDays(-2)); // todo: change to 90 days?
                
                return Response<FileMetaData>.Success(new FileMetaData
                {
                    FileName = reportFile.FileName, ContentType = reportFile.ContentType, Bytes = reportFile.Content
                });
            }
            catch (Exception e)
            {
                _logger.Error(e, "Failed to fetch report file for reportGuid: {reportGuid", reportGuid);
                return Response<FileMetaData>.Failed("Failed to fetch report file");
            }
        }

        public async Task<Response> TriggerReportAsync(Guid reportGuid)
        {
            try
            {
                var report = await _context.Reports.AsNoTracking()
                    .Where(x => x.ReportGuid == reportGuid).FirstOrDefaultAsync();

                if (report == null) return Response.Failed("Report not found.");

                var reportDto = ReportDto.ToDto(report);

                if (reportDto.Schedule == Schedule.Once)
                {
                    await EnqueueReportAsync(reportDto.ReportGuid, reportDto);
                }
                else
                {
                    _recurringJobManager.Trigger(reportDto.ReportGuid.ToString());
                }

                return Response.Success("Processing report");
                
            }
            catch (Exception e)
            {
                _logger.Error(e, "Failed to trigger report {reportGuid}", reportGuid);
                return Response.Failed("Failed to trigger report");
            }
        }

        public async Task<Response<List<int>>> GetEmailRecipientUserIds(Guid reportGuid)
        {
            try
            {
                var emailRecipients = await _context.ReportEmailRecipients
                    .AsNoTracking()
                    .Where(x => x.ReportGuid == reportGuid && x.IsArchived != true)
                    .Select(x => x.UserId)
                    .ToListAsync();

                return Response<List<int>>.Success(emailRecipients);
            }
            catch (Exception e)
            {
                _logger.Error(e, "Failed to trigger report {reportGuid}", reportGuid);
                return Response<List<int>>.Failed("Failed to trigger report");
            }
        }

        private Task ScheduleReportAsync(Guid reportGuid, ReportDto reportDto)
        {
            _logger.Debug("Scheduling report");

            var cronExpression = reportDto.Schedule.ToCron(reportDto.Time);

            _logger.Information("Scheduling report {reportName}, guid: {reportGuid} with cron: {cron}",
                reportDto.ReportName, reportGuid, cronExpression);

            switch (reportDto.Delivery)
            {
                case Delivery.Email:
                    _recurringJobManager.AddOrUpdate<IEmailReportJob>(reportGuid.ToString(),
                        x => x.InvokeAsync(reportGuid), cronExpression);
                    break;
                case Delivery.Folder:
                case Delivery.Browser:
                    throw new NotImplementedException();
                default:
                    throw new ArgumentOutOfRangeException();
            }

            _logger.Debug("Finished Scheduling report");
            return Task.CompletedTask;
        }

        private Task EnqueueReportAsync(Guid reportGuid, ReportDto reportDto)
        {
            _logger.Debug("Generating report now");

            switch (reportDto.Delivery)
            {
                case Delivery.Email:
                    BackgroundJob.Enqueue<IEmailReportJob>(x => x.InvokeAsync(reportGuid)); //persist the uUid into the report-processing
                    break;
                case Delivery.Folder:
                case Delivery.Browser:
                    throw new NotImplementedException();
                default:
                    throw new ArgumentOutOfRangeException();
            }

            _logger.Debug("Finished generating report now");
            return Task.CompletedTask;
        }

    }
}
