using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PbxHubApi.Common.ReportingModels;
using PbxHubApi.Database.Contexts.SqlServer;

namespace PbxHubApi.Services.Reporting
{
    public interface ICallStateFiltersService
    {
        Task<CallStateFilterDto> CreateCallStateFilter(int clientId, CallStateFilterDto stateDto);
        Task<CallStateFilterDto> GetCallStateFilterById(int stateId);
        Task<CallStateFilterDto> UpdateCallStateFilter(int stateId, CallStateFilterDto stateDto);
        Task<bool> DeleteCallStateFilter(int stateId);
        Task<bool> CallStateFilterExistsById(int stateId);
    }

    public class CallStateFiltersService : ICallStateFiltersService
    {
        private readonly SCdynePBXContext _context;

        public CallStateFiltersService(SCdynePBXContext context)
        {
            _context = context;
        }

        public async Task<CallStateFilterDto> CreateCallStateFilter(int clientId, CallStateFilterDto stateDto)
        {
            try
            {
                var state = CallStateFilterDto.FromDto(stateDto);

                state.ClientId = clientId;

                _context.CallStateFilters.Add(state);

                await _context.SaveChangesAsync();

                var id = state.Id;

                return await GetCallStateFilterById(id);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<CallStateFilterDto> GetCallStateFilterById(int stateId)
        {
            var stateDto = new CallStateFilterDto();

            stateDto.StateId = stateId;

            var state = await _context.CallStateFilters
                .AsNoTracking()
                .Where(x => (x.Id == stateId && x.IsDeleted != true))
                .FirstOrDefaultAsync();

            if (state == null)
            {
                return null;
            }

            stateDto = CallStateFilterDto.ToDto(state);

            return stateDto;
        }

        public async Task<CallStateFilterDto> UpdateCallStateFilter(int stateId, CallStateFilterDto stateDto)
        {
            try
            {
                var state = await _context.CallStateFilters
                    .AsNoTracking()
                    .Where(x => (x.Id == stateId) && (x.IsDeleted != true))
                    .FirstOrDefaultAsync();

                CallStateFilterDto.Merge(stateDto, ref state);

                _context.Entry(state).State = EntityState.Modified;

                await _context.SaveChangesAsync();

                return await GetCallStateFilterById(state.Id);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<bool> DeleteCallStateFilter(int stateId)
        {
            try
            {
                var state = await _context.CallStateFilters
                    .Where(x => x.Id == stateId)
                    .FirstOrDefaultAsync();

                if (state == null)
                {
                    return false;
                }

                state.IsDeleted = true;

                _context.Entry(state).State = EntityState.Modified;

                await _context.SaveChangesAsync();

                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

        public async Task<bool> CallStateFilterExistsById(int stateId)
        {
            return await _context.CallStateFilters
                .AnyAsync(x => (x.Id == stateId && x.IsDeleted != true));
        }
    }
}
