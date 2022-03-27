using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using PbxHubApi.Common.ReportingModels;
using PbxHubApi.Database.Contexts.SqlServer;

namespace PbxHubApi.Services.Reporting
{
    public interface IFiltersService
    {
        Task<(List<FilterDto>, int)> GetFiltersByClientId(int clientId, int pageNumber, int pageSize, string searchText);
        Task<FilterDto> CreateFilter(int clientId, FilterDto filterDto);
        Task<FilterDto> GetFilterById(int filterId);
        Task<bool> DeleteFilter(int filterId);
        Task<bool> FilterExistsById(int filterId);
    }

    public class FiltersService : IFiltersService
    {
        private readonly SCdynePBXContext _context;

        public FiltersService(SCdynePBXContext context)
        {
            _context = context;
        }

        public async Task<(List<FilterDto>, int)> GetFiltersByClientId(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var ret = new List<FilterDto>();

            var filterIdList = await _context.Filters
                .AsNoTracking()
                .Where(x => (x.ClientId == clientId)
                    && (string.IsNullOrEmpty(searchText) || x.Name.ToLower().Contains(searchText.ToLower()))
                    && x.IsDeleted != true)
                .Select(x => x.FilterId)
                .ToListAsync();

            int totalCount = filterIdList.Count;

            if (pageSize > 0)
            {
                filterIdList = filterIdList
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            if (filterIdList.Count > 0)
            {
                foreach (var x in filterIdList)
                {
                    var filter = await GetFilterById(x);
                    ret.Add(filter);
                }
            }

            return (ret, totalCount);
        }

        public async Task<FilterDto> CreateFilter(int clientId, FilterDto filterDto)
        {
            try
            {
                var filter = FilterDto.FromDto(filterDto);

                filter.ClientId = clientId;

                _context.Filters.Add(filter);

                await _context.SaveChangesAsync();

                var id = filter.FilterId;

                return await GetFilterById(id);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<FilterDto> GetFilterById(int filterId)
        {
            var filterDto = new FilterDto();

            filterDto.FilterId = filterId;

            var filter = await _context.Filters
                .AsNoTracking()
                .Where(x => (x.FilterId == filterId) && (x.IsDeleted != true))
                .FirstOrDefaultAsync();

            if (filter == null)
            {
                return null;
            }

            filterDto = FilterDto.ToDto(filter);

            return filterDto;
        }

        public async Task<bool> DeleteFilter(int filterId)
        {
            try
            {
                var filter = _context.Filters
                    .Where(x => x.FilterId == filterId)
                    .FirstOrDefault();

                if (filter == null)
                {
                    return false;
                }

                filter.IsDeleted = true;

                _context.Entry(filter).State = EntityState.Modified;

                await _context.SaveChangesAsync();

                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

        public async Task<bool> FilterExistsById(int filterId)
        {
            return await _context.Filters
                .AnyAsync(x => x.FilterId == filterId && x.IsDeleted != true);
        }
    }
}
