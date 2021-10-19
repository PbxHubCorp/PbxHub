using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PbxHubApi.Common.StaticPeerModels;
using PbxHubApi.Database.Contexts.SqlServer;

namespace PbxHubApi.Services
{
    public interface IStaticPeerService
    {
        Task<(List<StaticPeerDto>, int)> GetStaticPeers(int pageNumber, int pageSize, string searchText);
        Task<StaticPeerDto> CreateStaticPeer(StaticPeerDto staticPeer);
        Task<bool> StaticPeerExists(StaticPeerDto staticPeer);
        Task<StaticPeerDto> GetStaticPeerById(int staticPeerId);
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
                await _context.AddAsync(pbxPeer);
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

            var ret = StaticPeerDto.ToDto(pbxPeer);

            return ret;
        }

        public async Task<bool> StaticPeerExists(StaticPeerDto staticPeer)
        {
            return await _context.PbxStaticPeers
                .AnyAsync(x => x.StaticPeerName == staticPeer.StaticPeerName);
        }
    }
}
