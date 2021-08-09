using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PbxHubApi.Common.NumberRouteModels;
using PbxHubApi.Models.Contexts;
using PbxHubApi.Models.PbxModels;

namespace PbxHubApi.Services
{
    public interface IRootPhoneNumberService
    {
        Task<bool> RootNumberExists(PhoneNumber phoneNumber);
        Task<bool> RootNumberIdExists(int id);
        Task<RootPhoneNumber> AddRootPhoneNumber(PhoneNumber phonenumber);
        Task<RootPhoneNumber> GetRootPhoneNumber(int id);
        Task<bool> DeleteRootPhoneNumber(int id);
        Task<List<RootPhoneNumber>> GetRootPhoneNumbers(int pageNumber, int pageSize);
        Task<int> GetTotalRecords();
    }

    public class RootPhoneNumberService : IRootPhoneNumberService
    {
        private readonly CdynePBXContext _context;

        public RootPhoneNumberService(CdynePBXContext context)
        {
            _context = context;
        }

        public async Task<bool> RootNumberExists(PhoneNumber phonenumber)
        {
            return await _context.PhoneNumbers
                .AnyAsync(x => x.PhoneNumber1 == phonenumber.PhoneNumber1);
        }

        public async Task<bool> RootNumberIdExists(int id)
        {
            return await _context.PhoneNumbers
                .AnyAsync(x => x.Id == id);
        }

        public async Task<RootPhoneNumber> AddRootPhoneNumber(PhoneNumber phonenumber)
        {
            //we already check for conflicts in the controller so just add it.
            phonenumber.Id = default;
            phonenumber.EntryDate = default;

            _context.PhoneNumbers.Add(phonenumber);
            await _context.SaveChangesAsync();

            return await GetRootPhoneNumber(phonenumber.Id);
        }

        public async Task<RootPhoneNumber> GetRootPhoneNumber(int id)
        {
            //we already verified it exists in the controller so get it.
            var number = await _context.PhoneNumbers
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            var hasroute = await _context.NumberPools
                .Where(x => x.PhoneNumber == number.PhoneNumber1)
                .FirstOrDefaultAsync();

            return new RootPhoneNumber()
            {
                PhoneNumber = number,
                HasRoute = hasroute != default,
                ClientName = _context.Clients
                    .Where(x => x.ClientId == number.ClientId)
                    .Select(x => x.ClientName)
                    .FirstOrDefault()
            };
        }

        public async Task<bool> DeleteRootPhoneNumber(int id)
        {
            //we already verified it exists in the controller so just remove it.
            try
            {
                var number = await _context.PhoneNumbers
                    .Where(x => x.Id == id)
                    .FirstOrDefaultAsync();

                var routes = await _context.NumberPools
                    .Where(x => x.PhoneNumber == number.PhoneNumber1)
                    .ToListAsync(); //maybedo add a column to this table for rootphonenumber id and then change put and post in the numberroute service to manage it as needed

                if (routes.Count > 0)
                {
                    _context.NumberPools.RemoveRange(routes);
                }

                _context.Remove(number);
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                return false; //Add Log
            }

            return true;
        }

        public async Task<List<RootPhoneNumber>> GetRootPhoneNumbers(int pageNumber, int pageSize)
        {
            //we already verified it exists in the controller so get it.
            var ret = new List<RootPhoneNumber>();

            var numbers = await _context.PhoneNumbers
                .AsNoTracking()                
                .ToListAsync();

            if (pageSize > 0)
            {
                numbers = numbers
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)                    
                    .ToList();
            }

            if (numbers.Count > 0)
            {
                foreach (var number in numbers)
                {
                    ret.Add(new RootPhoneNumber()
                    {
                        PhoneNumber = number,
                        HasRoute = await _context.NumberPools
                            .Where(x => x.PhoneNumber == number.PhoneNumber1)
                            .FirstOrDefaultAsync() != default,
                        ClientName = _context.Clients
                            .Where(x => x.ClientId == number.ClientId)
                            .Select(x => x.ClientName)
                            .FirstOrDefault()
                    });
                }
            }

            return ret;
        }

        public async Task<int> GetTotalRecords()
        {
            return await _context.PhoneNumbers
                .AsNoTracking()
                .CountAsync();
        }
    }
}
