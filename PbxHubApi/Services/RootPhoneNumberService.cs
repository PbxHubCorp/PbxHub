using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHubApi.Common.NumberRouteModels;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Services
{
    public interface IRootPhoneNumberService
    {
        Task<(List<RootPhoneNumber>, int)> GetRootPhoneNumbers(int pageNumber, int pageSize, string searchText);
        Task<int> GetRootPhoneNumbersCount(string searchText);
        Task<RootPhoneNumber> CreateRootPhoneNumber(PhoneNumberDto pnDto);
        Task<RootPhoneNumber> GetRootPhoneNumberById(int phoneNumberId);
        Task<RootPhoneNumber> UpdateRootPhoneNumber(PhoneNumberDto pnDto);
        Task<bool> DeleteRootPhoneNumber(int phoneNumberId);
        Task<bool> RootPhoneNumberExistsById(int phoneNumberId);
        Task<bool> RootPhoneNumberExists(PhoneNumberDto pnDto);
    }

    public class RootPhoneNumberService : IRootPhoneNumberService
    {
        private readonly SCdynePBXContext _context;

        public RootPhoneNumberService(SCdynePBXContext context)
        {
            _context = context;
        }

        public async Task<(List<RootPhoneNumber>, int)> GetRootPhoneNumbers(int pageNumber, int pageSize, string searchText)
        {
            //we already verified it exists in the controller so get it.
            var ret = new List<RootPhoneNumber>();

            var numbers = await _context.PhoneNumbers
                .AsNoTracking()
                .ToListAsync();

            if (!string.IsNullOrEmpty(searchText))
            {
                if (int.TryParse(searchText, out int searchnumber))
                {
                    numbers = numbers
                        .Where(x => string.IsNullOrEmpty(searchText) || x.PhoneNumber1.ToString().ToLower().Contains(searchText.ToLower()))
                        .ToList();
                }
                else
                {
                    var clientids = await _context.Clients
                            .Where(x => x.ClientName.ToLower().Contains(searchText.ToLower()))
                            .Select(x => x.ClientId)
                            .ToListAsync();

                    numbers = numbers
                        .Where(x => clientids.Contains(x.ClientId))
                        .ToList();
                }
            }

            if (numbers.Count > 0)
            {
                numbers = numbers
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            var totalCount = await _context.PhoneNumbers.CountAsync();

            if (numbers.Count > 0)
            {
                foreach (var number in numbers)
                {
                    ret.Add(new RootPhoneNumber()
                    {
                        PhoneNumber = PhoneNumberDto.ToDto(number),
                        HasRoute = await _context.NumberPools
                            .Where(x => x.PhoneNumber == number.PhoneNumber1)
                            .FirstOrDefaultAsync() != default,
                        ClientName = _context.Clients
                            .Where(x => x.ClientId == number.ClientId)
                            .Select(x => x.ClientName)
                            .FirstOrDefault(),
                        Archive = number.Archive
                    });
                }
            }

            return (ret, totalCount);
        }

        public async Task<int> GetRootPhoneNumbersCount(string searchText)
        {
            return await _context.PhoneNumbers
                .AsNoTracking()
                .Where(x => string.IsNullOrEmpty(searchText) || x.PhoneNumber1.ToString().ToLower().Contains(searchText.ToLower()))
                .CountAsync();
        }

        public async Task<RootPhoneNumber> CreateRootPhoneNumber(PhoneNumberDto pnDto)
        {
            try
            {
                var phoneNumber = PhoneNumberDto.FromDto(pnDto);
                //we already check for conflicts in the controller so just add it.
                phoneNumber.Id = default;
                phoneNumber.EntryDate = default;

                _context.PhoneNumbers.Add(phoneNumber);
                await _context.SaveChangesAsync();

                return await GetRootPhoneNumberById(phoneNumber.Id);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<RootPhoneNumber> GetRootPhoneNumberById(int phoneNumberId)
        {
            //we already verified it exists in the controller so get it.
            var number = await _context.PhoneNumbers
                .Where(x => x.Id == phoneNumberId)
                .FirstOrDefaultAsync();

            var hasroute = await _context.NumberPools
                .Where(x => x.PhoneNumber == number.PhoneNumber1)
                .FirstOrDefaultAsync();

            return new RootPhoneNumber()
            {
                PhoneNumber = PhoneNumberDto.ToDto(number),
                HasRoute = hasroute != default,
                ClientName = _context.Clients
                    .Where(x => x.ClientId == number.ClientId)
                    .Select(x => x.ClientName)
                    .FirstOrDefault(),
                Archive = number.Archive
            };
        }

        public async Task<RootPhoneNumber> UpdateRootPhoneNumber(PhoneNumberDto pnDto)
        {
            try
            {
                var phoneNumber = PhoneNumberDto.FromDto(pnDto);

                var number = await _context.PhoneNumbers
                        .Where(x => x.Id == phoneNumber.Id)
                        .FirstOrDefaultAsync();

                if (number.ClientId != 1)
                {
                    return await GetRootPhoneNumberById(number.Id);
                }

                if (number == phoneNumber)
                {
                    return await GetRootPhoneNumberById(number.Id);
                }
                else
                {
                    number.ClientId = phoneNumber.ClientId;
                    number.Archive = false;
                    _context.Entry(number).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                    return await GetRootPhoneNumberById(number.Id);
                }
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<bool> DeleteRootPhoneNumber(int phoneNumberId)
        {
            //we already verified it exists in the controller so just remove it.
            try
            {
                var number = await _context.PhoneNumbers
                    .Where(x => x.Id == phoneNumberId)
                    .FirstOrDefaultAsync();

                var routes = await _context.NumberPools
                    .Where(x => x.PhoneNumber == number.PhoneNumber1)
                    .ToListAsync(); //maybedo add a column to this table for rootphonenumber id and then change put and post in the numberroute service to manage it as needed

                if (routes.Count > 0)
                {
                    _context.NumberPools.RemoveRange(routes);
                }

                if (number.ClientId != 1)
                {
                    number.ClientId = 1;
                }
                else
                {
                    number.Archive = true;
                }
                _context.Entry(number).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false; //Add Log
            }
        }

        public async Task<bool> RootPhoneNumberExistsById(int phoneNumberId)
        {
            return await _context.PhoneNumbers
                .AnyAsync(x => x.Id == phoneNumberId);
        }

        public async Task<bool> RootPhoneNumberExists(PhoneNumberDto pnDto)
        {
            return await _context.PhoneNumbers
                .AnyAsync(x => x.PhoneNumber1 == pnDto.PhoneNumber1);
        }
    }
}
