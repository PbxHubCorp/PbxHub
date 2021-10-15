using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PbxHubApi.Helpers;
using PbxHubApi.Common.ServerModels;
using PbxHubApi.Database.Contexts.SqlServer;

namespace PbxHubApi.Services
{
    public interface IPbxServerService
    {
        Task<(List<PbxServerDto>, int)> GetServers(int pageNumber, int pageSize, string searchText);        
        Task<PbxServerDto> CreatePbxServer(PbxServerDto pbxServer);
        Task<PbxServerDto> GetPbxServerByName(string machineName);
        Task<PbxServerDto> UpdatePbxServer(string machineName, PbxServerDto pbxServer);
        Task<bool> DeletePbxServer(string machineName);
        Task<bool> PbxServerExists(PbxServerDto pbxServer);
        Task<bool> PbxServerExistsByName(string machineName);
    }

    public class PbxServerService : IPbxServerService
    {
        private readonly SCdynePBXContext _context;
        public PbxServerService(SCdynePBXContext context)
        {
            _context = context;
        }

        public async Task<(List<PbxServerDto>, int)> GetServers(int pageNumber, int pageSize, string searchText)
        {
            var PbxList = await _context.PbxSettings
                .AsNoTracking()
                .Where(x => string.IsNullOrEmpty(searchText) || x.PbxmachineName.ToLower().Contains(searchText.ToLower()))
                .ToListAsync();

            int totalCount = PbxList.Count;

            if (pageSize > 0)
            {
                PbxList = PbxList
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            var ret = new List<PbxServerDto>();

            foreach (var p in PbxList)
            {
                var s = PbxServerDto.ToDto(p);
                s.PbxIp = UtilityHelper.IntToIPString(p.PbxIp);
                ret.Add(s);
            }

            return (ret, totalCount);
        }

        public async Task<PbxServerDto> CreatePbxServer(PbxServerDto pbxServer)
        {
            try
            {
                var pbxSetting = PbxServerDto.FromDto(pbxServer);
                pbxSetting.PbxIp = UtilityHelper.IPStringToInt(pbxServer.PbxIp);
                await _context.AddAsync(pbxSetting);
                await _context.SaveChangesAsync();
                return await GetPbxServerByName(pbxSetting.PbxmachineName);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<PbxServerDto> GetPbxServerByName(string machineName)
        {
            var pbxSetting = await _context.PbxSettings
                .FirstAsync(x => x.PbxmachineName == machineName);
            var ret = PbxServerDto.ToDto(pbxSetting);
            ret.PbxIp = UtilityHelper.IntToIPString(pbxSetting.PbxIp);
            return ret;
        }

        public async Task<PbxServerDto> UpdatePbxServer(string machineName, PbxServerDto pbxServer)
        {
            try
            {
                var pbxSetting = await _context.PbxSettings
                    .FirstAsync(x => x.PbxmachineName == machineName);

                PbxServerDto.Merge(pbxServer, ref pbxSetting);
                pbxSetting.PbxIp = UtilityHelper.IPStringToInt(pbxServer.PbxIp);

                _context.Entry(pbxSetting).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                
                return await GetPbxServerByName(machineName);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<bool> DeletePbxServer(string machineName)
        {
            try
            {
                var pbxSetting = await _context.PbxSettings
                    .FirstAsync(x => x.PbxmachineName == machineName);

                _context.PbxSettings.Remove(pbxSetting);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

        public async Task<bool> PbxServerExists(PbxServerDto pbxServer)
        {
            return await _context.PbxSettings
                .AnyAsync(x => x.PbxmachineName == pbxServer.HostName);
        }

        public async Task<bool> PbxServerExistsByName(string machineName)
        {
            return await _context.PbxSettings
                .AnyAsync(x => x.PbxmachineName == machineName);
        }
    }
}
