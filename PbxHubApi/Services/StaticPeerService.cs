using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PbxHubApi.Common.MaintenanceModels;
using PbxHubApi.Database.Contexts.SqlServer;

namespace PbxHubApi.Services
{
    public interface IStaticPeerService
    {
        Task<(List<StaticPeerDto>, int)> GetStaticPeers(int pageNumber, int pageSize, string searchText);
        Task<StaticPeerDto> CreateStaticPeer(StaticPeerDto staticPeer);
        Task<StaticPeerDto> GetStaticPeerById(int staticPeerId);
        Task<StaticPeerDto> UpdateStaticPeer(int staticPeerId, StaticPeerDto staticPeer);
        Task<bool> DeleteStaticPeer(int staticPeerId);
        Task<bool> StaticPeerExists(StaticPeerDto staticPeer);
        Task<bool> StaticPeerExistsById(int staticPeerId);
    }

    public class StaticPeerService : IStaticPeerService
    {
        private readonly SCdynePBXContext _context;
        public StaticPeerService(SCdynePBXContext context)
        {
            _context = context;
        }

        public async Task<(List<StaticPeerDto>, int)> GetStaticPeers(int pageNumber, int pageSize, string searchText)
        {
            var PeerList = await _context.PbxStaticPeers
                .AsNoTracking()
                .Where(x => string.IsNullOrEmpty(searchText) || x.StaticPeerName.ToLower().Contains(searchText.ToLower()))
                .ToListAsync();

            int totalCount = PeerList.Count;

            if (pageSize > 0)
            {
                PeerList = PeerList
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            var ret = new List<StaticPeerDto>();

            foreach (var p in PeerList)
            {
                var s = StaticPeerDto.ToDto(p);
                ret.Add(s);
            }

            return (ret, totalCount);
        }

        public async Task<StaticPeerDto> CreateStaticPeer(StaticPeerDto staticPeer)
        {
            try
            {
                var pbxPeer = StaticPeerDto.FromDto(staticPeer);
                pbxPeer.DefaultDialPlan = Guid.Parse("E14E3EA6-5107-4C95-B594-A24C471D21C1");
                await _context.PbxStaticPeers.AddAsync(pbxPeer);
                await _context.SaveChangesAsync();
                return await GetStaticPeerById(pbxPeer.StaticPeerId);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<StaticPeerDto> GetStaticPeerById(int staticPeerId)
        {
            var pbxPeer = await _context.PbxStaticPeers
                .FirstAsync(x => x.StaticPeerId == staticPeerId);

            if (pbxPeer == null)
            {
                return null;
            }

            return StaticPeerDto.ToDto(pbxPeer);
        }

        public async Task<StaticPeerDto> UpdateStaticPeer(int staticPeerId, StaticPeerDto staticPeer)
        {
            try
            {
                var pbxPeer = await _context.PbxStaticPeers
                    .FirstAsync(x => x.StaticPeerId == staticPeerId);

                StaticPeerDto.Merge(staticPeer, ref pbxPeer);

                _context.Entry(pbxPeer).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return await GetStaticPeerById(staticPeerId);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<bool> DeleteStaticPeer(int staticPeerId)
        {
            try
            {
                var pbxPeer = await _context.PbxStaticPeers
                    .FirstAsync(x => x.StaticPeerId == staticPeerId);

                _context.PbxStaticPeers.Remove(pbxPeer);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

        public async Task<bool> StaticPeerExists(StaticPeerDto staticPeer)
        {
            return await _context.PbxStaticPeers
                .AnyAsync(x => x.StaticPeerKey == staticPeer.StaticPeerKey);
        }

        public async Task<bool> StaticPeerExistsById(int staticPeerId)
        {
            return await _context.PbxStaticPeers
                .AnyAsync(x => x.StaticPeerId == staticPeerId);
        }
    }
}
