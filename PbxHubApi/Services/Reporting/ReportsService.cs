using System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;
using Hangfire;
using Hangfire.Common;
using PbxHub.Infrastructure.Reporting.Utilities;
using PbxHubApi.Common.ReportingModels;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHub.Portal.Features.Reporting;
using PbxHub.Portal.Features.Reporting.Enums;

namespace PbxHubApi.Services.Reporting
{
    public interface IReportsService
    {
        Task<(List<ReportDto>, int)> GetReportsByClientId(int clientId, int pageNumber, int pageSize, string searchText);
        Task<ReportDto> CreateReport(int clientId, ReportDto reportDto);
        Task<ReportDto> GetReportById(int reportId);
        Task<ReportDto> UpdateReport(int reportId, ReportDto reportDto);
        Task<bool> DeleteReport(int reportId);
        Task<bool> ReportExistsById(int reportId);
    }

    public class ReportsService : IReportsService
    {
        private readonly SCdynePBXContext _context;
        private readonly IBackgroundJobClient _backgroundJobClient;
        private readonly IRecurringJobManager _recurringJobManager;

        public ReportsService(SCdynePBXContext context, IBackgroundJobClient backgroundJobClient, IRecurringJobManager recurringJobManager)
        {
            _context = context;
            _backgroundJobClient = backgroundJobClient;
            _recurringJobManager = recurringJobManager;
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
                    var report = await GetReportById(x);
                    ret.Add(report);
                }
            }

            return (ret, totalCount);
        }

        public async Task<ReportDto> CreateReport(int clientId, ReportDto reportDto)
        {
            try
            {
                var report = ReportDto.FromDto(reportDto);

                report.ClientId = clientId;

                _context.Reports.Add(report);

                var jobReportGuid = Guid.NewGuid();

                //var jobTask = reportDto.Delivery switch
                //{
                //    Delivery.Email => _reportProcessor.EmailReportAsync(new ReportRequest("test-emailer")),
                //    Delivery.Folder => _reportProcessor.ExportReportToFolderAsync(new ReportRequest("test-folder")),
                //    Delivery.Browser => throw new NotImplementedException(),
                //    _ => throw new ArgumentOutOfRangeException()
                //};

                if (reportDto.Schedule != Schedule.Once)
                {
                    var cronExpression = reportDto.Schedule.ToCron(reportDto.Time.AddSeconds(10));

                    _recurringJobManager.AddOrUpdate<IReportProcessor>(jobReportGuid.ToString(), x => x.EmailReportAsync(new ReportRequest("test-emailer")), cronExpression);
                }
                else
                {
                    _backgroundJobClient.Enqueue<IReportProcessor>(x => x.GenerateReportAsync(new ReportRequest("test one-time-run"))); //notify UI that it's done
                }

                //store jobid with reportid in pbxContext

                await _context.SaveChangesAsync();

                var id = report.Id;

                return await GetReportById(id);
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

        public async Task<ReportDto> UpdateReport(int reportId, ReportDto reportDto)
        {
            try
            {
                var report = await _context.Reports
                    .AsNoTracking()
                    .Where(x => (x.Id == reportId) && (x.IsDeleted != true))
                    .FirstOrDefaultAsync();

                ReportDto.Merge(reportDto, ref report);

                _context.Entry(report).State = EntityState.Modified;

                await _context.SaveChangesAsync();

                return await GetReportById(report.Id);
            }
            catch (DbUpdateConcurrencyException)
            {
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
    }
}
