using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PbxHubApi.Common.ReportingModels;
using PbxHubApi.Database.Contexts.SqlServer;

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
        Task<IEnumerable<string>> GetDeliveries();
        Task<IEnumerable<string>> GetTypes();
        Task<IEnumerable<string>> GetSchedules();
    }

    public class ReportsService : IReportsService
    {
        private enum Delivery
        {
            Email = 1,
            Folder,
            Manual
        }

        private enum Type
        {
            Excel = 1,
            CSV,
            Graph
        }

        private enum Schedule
        {
            Daily = 1,
            Weekly,
            Monthly,
            Manual
        }

        private readonly SCdynePBXContext _context;

        public ReportsService(SCdynePBXContext context)
        {
            _context = context;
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

                _context.Reports.Add(report);

                await _context.SaveChangesAsync();

                var id = report.Id;

                return await GetReportById(id);
            }
            catch (DbUpdateConcurrencyException)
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
                var report = _context.Reports
                    .Where(x => x.Id == reportId)
                    .FirstOrDefault();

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

        public async Task<IEnumerable<string>> GetDeliveries()
        {
            return Enum.GetNames<Delivery>();
        }

        public async Task<IEnumerable<string>> GetTypes()
        {
            return Enum.GetNames<Type>();
        }

        public async Task<IEnumerable<string>> GetSchedules()
        {
            return Enum.GetNames<Schedule>();
        }
    }
}
