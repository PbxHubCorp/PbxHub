using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PbxHubApi.Common.MaintenanceModels;
using PbxHubApi.Database.Contexts.SqlServer;

namespace PbxHubApi.Services
{
    public interface IMonitorStorageLocatioinService
    {
        Task<(List<MonitorStorageLocationDto>, int)> GetMonitorStorageLocations(int pageNumber, int pageSize, string searchText);
        Task<MonitorStorageLocationDto> CreateMonitorStorageLocation(MonitorStorageLocationDto monitorStorageLocationDto);
        Task<MonitorStorageLocationDto> GetMonitorStorageLocationById(int monitorStorageLocationId);
        Task<MonitorStorageLocationDto> UpdateMonitorStorageLocation(int monitorStorageLocationId, MonitorStorageLocationDto monitorStorageLocationDto);
        Task<bool> DeleteMonitorStorageLocation(int monitorStorageLocationId);
        Task<bool> MonitorStorageLocationExists(MonitorStorageLocationDto monitorStorageLocationDto);
        Task<bool> MonitorStorageLocationExistsById(int monitorStorageLocationId);
    }

    public class MonitorStorageLocationService : IMonitorStorageLocatioinService
    {
        private readonly SCdynePBXContext _context;
        public MonitorStorageLocationService(SCdynePBXContext context)
        {
            _context = context;
        }

        public async Task<(List<MonitorStorageLocationDto>, int)> GetMonitorStorageLocations(int pageNumber, int pageSize, string searchText)
        {
            var monitorStorageLocations = await _context.MonitorStorageLocations
                .AsNoTracking()
                .Where(x => string.IsNullOrEmpty(searchText) || x.MonitorStorageLocationName.ToLower().Contains(searchText.ToLower()))
                .ToListAsync();

            int totalCount = monitorStorageLocations.Count;

            if (pageSize > 0)
            {
                monitorStorageLocations = monitorStorageLocations
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            var ret = new List<MonitorStorageLocationDto>();

            foreach (var msl in monitorStorageLocations)
            {
                var mslDto = MonitorStorageLocationDto.ToDto(msl);
                ret.Add(mslDto);
            }

            return (ret, totalCount);
        }

        public async Task<MonitorStorageLocationDto> CreateMonitorStorageLocation(MonitorStorageLocationDto monitorStorageLocationDto)
        {
            try
            {
                var monitorStorageLocation = MonitorStorageLocationDto.FromDto(monitorStorageLocationDto);
                monitorStorageLocation.EntryDate = DateTime.UtcNow;
                await _context.MonitorStorageLocations.AddAsync(monitorStorageLocation);
                await _context.SaveChangesAsync();
                return await GetMonitorStorageLocationById(monitorStorageLocation.MonitorStorageLocationId);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<MonitorStorageLocationDto> GetMonitorStorageLocationById(int monitorStorageLocationId)
        {
            var monitorStorageLocation = await _context.MonitorStorageLocations
                .FirstAsync(x => x.MonitorStorageLocationId == monitorStorageLocationId);

            if (monitorStorageLocation == null)
            {
                return null;
            }

            return MonitorStorageLocationDto.ToDto(monitorStorageLocation);
        }

        public async Task<MonitorStorageLocationDto> UpdateMonitorStorageLocation(int monitorStorageLocationId, MonitorStorageLocationDto monitorStorageLocationDto)
        {
            try
            {
                var monitorStorageLocation = await _context.MonitorStorageLocations
                    .FirstAsync(x => x.MonitorStorageLocationId == monitorStorageLocationId);

                MonitorStorageLocationDto.Merge(monitorStorageLocationDto, ref monitorStorageLocation);

                _context.Entry(monitorStorageLocation).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return await GetMonitorStorageLocationById(monitorStorageLocationId);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<bool> DeleteMonitorStorageLocation(int monitorStorageLocationId)
        {
            try
            {
                var monitorStorageLocation = await _context.MonitorStorageLocations
                    .FirstAsync(x => x.MonitorStorageLocationId == monitorStorageLocationId);

                _context.MonitorStorageLocations.Remove(monitorStorageLocation);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

        public async Task<bool> MonitorStorageLocationExists(MonitorStorageLocationDto monitorStorageLocationDto)
        {
            return await _context.MonitorStorageLocations
                .AnyAsync(x => x.MonitorStorageLocationName == monitorStorageLocationDto.MonitorStorageLocationName);
        }

        public async Task<bool> MonitorStorageLocationExistsById(int monitorStorageLocationId)
        {
            return await _context.MonitorStorageLocations
                .AnyAsync(x => x.MonitorStorageLocationId == monitorStorageLocationId);
        }
    }
}
