using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PbxHubApi.Common.CallBlockingModels;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Services
{
    public interface IBlockNumberService
    {
        Task<(List<BlockNumber>, int)> GetBlockNumbersByCliendId(int clientId, int pageNumber, int pageSize, string searchText);
        Task<int> GetBlockNumbersCount(int clientId, string searchText);
        Task<BlockNumber> CreateBlockNumber(int clientId, BlockNumber bn);
        Task<BlockNumber> GetBlockNumberById(int blockNumberId);
        Task<BlockNumber> UpdateBlockNumber(int blockNumberId, BlockNumber nbn);
        Task<bool> DeleteBlockNumber(int blockNumberId);
        Task<bool> BlockNumberExistsById(int blockNumberId);
    }

    public class BlockNumberService : IBlockNumberService
    {
        private readonly SCdynePBXContext _context;

        public BlockNumberService(SCdynePBXContext context)
        {
            _context = context;
        }

        public async Task<(List<BlockNumber>, int)> GetBlockNumbersByCliendId(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var ret = new List<BlockNumber>();
            var abuseIdList = await _context.Abuses
                .AsNoTracking()
                .Where(x => x.ClientId == clientId && (string.IsNullOrEmpty(searchText) || x.PhoneNumber.ToString().ToLower().Contains(searchText.ToLower())))
                .Select(x => x.Id)
                .ToListAsync();

            int totalCount = abuseIdList.Count;

            if (pageSize > 0)
            {
                abuseIdList = abuseIdList
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            if (abuseIdList.Count > 0)
            {
                foreach (var x in abuseIdList)
                {
                    var bn = await GetBlockNumberById(x);
                    ret.Add(bn);
                }
            }

            return (ret, totalCount);
        }

        public async Task<int> GetBlockNumbersCount(int clientId, string searchText)
        {
            return await _context.Abuses
                .AsNoTracking()
                .Where(x =>
                    x.ClientId == clientId &&
                    (string.IsNullOrEmpty(searchText) || x.PhoneNumber.ToString().ToLower().Contains(searchText.ToLower())))
                .CountAsync();
        }

        public async Task<BlockNumber> CreateBlockNumber(int clientId, BlockNumber bn)
        {
            try
            {
                Abuse ab = new Abuse();

                ab.ClientId = clientId;
                ab.Description = bn.Description;
                ab.EntryDate = bn.EntryDate;
                ab.Expiration = bn.Expiration;
                ab.PhoneNumber = bn.PhoneNumber;
                ab.UserId = bn.UserId;

                switch (bn.Direction)
                {
                    case BlockDirection.Inbound:
                        ab.Inbound = true;
                        ab.Outbound = false;
                        break;
                    case BlockDirection.Outboud:
                        ab.Outbound = true;
                        ab.Inbound = false;
                        break;
                    case BlockDirection.Both:
                        ab.Inbound = true;
                        ab.Outbound = true;
                        break;
                }

                _context.Abuses.Add(ab);
                await _context.SaveChangesAsync();
                var id = ab.Id;

                return await GetBlockNumberById(id);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<BlockNumber> GetBlockNumberById(int blockNumberId)
        {
            var BN = new BlockNumber();

            BN.Id = blockNumberId;

            var abuse = await _context.Abuses
                .AsNoTracking()
                .Where(x => x.Id == blockNumberId)
                .FirstOrDefaultAsync();

            BN.EntryDate = abuse.EntryDate;

            if (abuse.Inbound == true)
            {
                BN.Direction = BlockDirection.Inbound;
            }
            if (abuse.Outbound == true)
            {
                BN.Direction = BlockDirection.Outboud;
            }
            if (abuse.Inbound == true && abuse.Outbound == true)
            {
                BN.Direction = BlockDirection.Both;
            }

            BN.Description = abuse.Description;
            BN.ClientId = abuse.ClientId;
            BN.Expiration = abuse.Expiration;
            BN.UserId = abuse.UserId;
            BN.PhoneNumber = abuse.PhoneNumber;

            return BN;
        }

        public async Task<BlockNumber> UpdateBlockNumber(int blockNumberId, BlockNumber nbn)
        {
            try
            {
                var ab = await _context.Abuses
                    .AsNoTracking()
                    .Where(x => x.Id == blockNumberId)
                    .FirstOrDefaultAsync();

                ab.ClientId = nbn.ClientId;
                ab.Description = nbn.Description;
                ab.EntryDate = nbn.EntryDate;
                ab.Expiration = nbn.Expiration;
                ab.PhoneNumber = nbn.PhoneNumber;
                ab.UserId = nbn.UserId;

                switch (nbn.Direction)
                {
                    case BlockDirection.Inbound:
                        ab.Inbound = true;
                        ab.Outbound = false;
                        break;
                    case BlockDirection.Outboud:
                        ab.Outbound = true;
                        ab.Inbound = false;
                        break;
                    case BlockDirection.Both:
                        ab.Inbound = true;
                        ab.Outbound = true;
                        break;
                }

                _context.Entry(ab).State = EntityState.Modified;

                await _context.SaveChangesAsync();

                return await GetBlockNumberById(ab.Id);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<bool> DeleteBlockNumber(int blockNumberId)
        {
            try
            {
                var abuse = _context.Abuses
                    .Where(x => x.Id == blockNumberId)
                    .FirstOrDefault();

                if (abuse == null)
                {
                    return false;
                }

                _context.Abuses.Remove(abuse);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

        public async Task<bool> BlockNumberExistsById(int blockNumberId)
        {
            return await _context.Abuses
                .AnyAsync(x => x.Id == blockNumberId);
        }
    }
}
