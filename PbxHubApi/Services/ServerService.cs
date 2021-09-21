using Microsoft.EntityFrameworkCore;
using PbxHubApi.Common.ServerModels;
using PbxHubApi.Database.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PbxHubApi.Services
{
    public interface IServerService
    {
        Task<(List<Server>, int)> GetServers(int pageNumber, int pageSize, string searchText);
    }

    public class ServerService : IServerService
    {
        private readonly CdynePBXContext _context;
        public ServerService(CdynePBXContext context)
        {
            _context = context;
        }

        public async Task<(List<Server>, int)> GetServers(int pageNumber, int pageSize, string searchText)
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

            var ret = new List<Server>();
            foreach (var p in PbxList)
            {
                var s = new Server
                {
                    id = p.PbxIp,
                    PbxIp = Helpers.UtilityHelper.InttoIP(p.PbxIp).ToString(),
                    PbxmachineName = p.PbxmachineName,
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



    }
}
