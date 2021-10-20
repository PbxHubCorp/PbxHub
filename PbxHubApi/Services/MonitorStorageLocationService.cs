using Microsoft.EntityFrameworkCore;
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
            var locations = await _context.MonitorStorageLocations
                .AsNoTracking()
                .Where(x => string.IsNullOrEmpty(searchText) || x.MonitorStorageLocationName.ToLower().Contains(searchText.ToLower()))
                .ToListAsync();

            int totalCount = locations.Count;

            if (pageSize > 0)
            {
                locations = locations
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            var ret = new List<MonitorStorageLocationDto>();

            foreach (var l in locations)
            {
                var s = MonitorStorageLocationDto.ToDto(l);
                ret.Add(s);
            }

            return (ret, totalCount);
        }
    }
}
