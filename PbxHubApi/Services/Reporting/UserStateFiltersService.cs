using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PbxHubApi.Common.ReportingModels;
using PbxHubApi.Database.Contexts.SqlServer;

namespace PbxHubApi.Services.Reporting
{
    public interface IUserStateFiltersService
    {
        Task<UserStateFilterDto> CreateUserStateFilter(int clientId, UserStateFilterDto stateDto);
        Task<UserStateFilterDto> GetUserStateFilterById(int stateId);
        Task<UserStateFilterDto> UpdateUserStateFilter(int stateId, UserStateFilterDto stateDto);
        Task<bool> DeleteUserStateFilter(int stateId);
        Task<bool> UserStateFilterExistsById(int stateId);
    }

    public class UserStateFiltersService : IUserStateFiltersService
    {
        private readonly SCdynePBXContext _context;

        public UserStateFiltersService(SCdynePBXContext context)
        {
            _context = context;
        }

        public async Task<UserStateFilterDto> CreateUserStateFilter(int clientId, UserStateFilterDto stateDto)
        {
            try
            {
                var state = UserStateFilterDto.FromDto(stateDto);

                state.ClientId = clientId;

                _context.UserStateFilters.Add(state);

                await _context.SaveChangesAsync();

                var id = state.Id;

                return await GetUserStateFilterById(id);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<UserStateFilterDto> GetUserStateFilterById(int stateId)
        {
            var stateDto = new UserStateFilterDto();

            stateDto.StateId = stateId;

            var state = await _context.UserStateFilters
                .AsNoTracking()
                .Where(x => (x.IsDeleted != true && x.Id == stateId))
                .FirstOrDefaultAsync();

            if (state == null)
            {
                return null;
            }

            stateDto = UserStateFilterDto.ToDto(state);

            return stateDto;
        }

        public async Task<UserStateFilterDto> UpdateUserStateFilter(int stateId, UserStateFilterDto stateDto)
        {
            try
            {
                var state = await _context.UserStateFilters
                    .AsNoTracking()
                    .Where(x => (x.Id == stateId) && (x.IsDeleted != true))
                    .FirstOrDefaultAsync();

                UserStateFilterDto.Merge(stateDto, ref state);

                _context.Entry(state).State = EntityState.Modified;

                await _context.SaveChangesAsync();

                return await GetUserStateFilterById(state.Id);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<bool> DeleteUserStateFilter(int stateId)
        {
            try
            {
                var state = await _context.UserStateFilters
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

        public async Task<bool> UserStateFilterExistsById(int stateId)
        {
            return await _context.UserStateFilters
                .AnyAsync(x => (x.Id == stateId && x.IsDeleted != true));
        }
    }
}
