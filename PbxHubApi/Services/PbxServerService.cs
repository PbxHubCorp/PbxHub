using Microsoft.EntityFrameworkCore;
using PbxHubApi.Common.ServerModels;
using PbxHubApi.Database.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PbxHubApi.Services
{
    public interface IPbxServerService
    {
        Task<(List<PbxServer>, int)> GetServers(int pageNumber, int pageSize, string searchText);
        Task<bool> PbxServerExists(PbxServer pbxServer);
        Task<PbxServer> CreatePbxServer(PbxServer pbxServer);
        Task<PbxServer> EditPbxServer(PbxServer pbxServer);
    }

    public class PbxServerService : IPbxServerService
    {
        private readonly CdynePBXContext _context;
        public PbxServerService(CdynePBXContext context)
        {
            _context = context;
        }

        public async Task<PbxServer> CreatePbxServer(PbxServer pbxServer)
        {
            throw new NotImplementedException();
        }

        public async Task<PbxServer> EditPbxServer(PbxServer pbxServer)
        {
            throw new NotImplementedException();
        }

        public async Task<(List<PbxServer>, int)> GetServers(int pageNumber, int pageSize, string searchText)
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

            var ret = new List<PbxServer>();
            foreach (var p in PbxList)
            {
                var s = new PbxServer
                {
                    id = p.PbxIp,
                    PbxIp = Helpers.UtilityHelper.InttoIP(p.PbxIp),
                    HostName = p.PbxmachineName,
                    Active = p.Active,
                    AllowRegistrations = p.AllowRegistrations,
                    MaxSessions = p.MaxSessions,
                    PreferredStaticPeer = p.PreferredStaticPeer,
                    Cdrserver = p.Cdrserver,
                    AllowOutboundDialPlan = p.AllowOutboundDialPlan,
                    LastStartDateTime = p.LastStartDateTime,
                    MaxDialerSessions = p.MaxDialerSessions,
                    RecHeartBeatServer = p.RecHeartBeatServer,
                    LogServer = p.LogServer

                };
                ret.Add(s);
                s = null;
            }

            return (ret, totalCount);
        }

        public async Task<bool> PbxServerExists(PbxServer pbxServer)
        {
            return await _context.PbxSettings
                .AnyAsync(x => x.PbxmachineName == pbxServer.HostName);
        }
    }
}
