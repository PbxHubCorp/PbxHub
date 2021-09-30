using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHubApi.Helpers;
using PbxHubApi.Common.ClientModels;
using PbxHubApi.Common.AuthModels;
using PbxHubApi.Common.Constants;
using PbxHubApi.Common.SharedModels;
using PbxHubApi.Database.Contexts;

namespace PbxHubApi.Services
{
    public interface IClientService
    {
        Task<(List<ClientDto>, int)> GetClients(int pageNumber, int pageSize, string searchText, int clientId = 0);
        Task<int> GetClientsCount(string searchText, int clientId = 0);
        Task<ClientDto> CreateClient(ClientDto clientDto);
        Task<ClientDto> GetClientById(int clientId);
        Task<ClientDto> UpdateClient(int clientId, ClientDto clientDto);
        Task<bool> DeleteClient(int clientId);
        Task<bool> Archive(int cid);
        Task<(bool, string)> GetPermission(LoginInfo loginInfo);
        Task<bool> ClientExistsById(int clientId);
        Task<List<DestinationType>> GetDetinationTypes();
        Task<(List<PbxTimeZoneDto>, int)> GetAllTimeZones(int pageNumber, int pageSize, string searchText);
    }

    public class ClientService : IClientService
    {
        private readonly CdynePBXContext _context;

        public ClientService(CdynePBXContext context)
        {
            _context = context;
        }

        public async Task<(List<ClientDto>, int)> GetClients(int pageNumber, int pageSize, string searchText, int clientId = 0)
        {
            List<ClientDto> clients = new List<ClientDto>();

            if (clientId == 0)
            {
                clients = await _context.Clients
                    .Where(x => 
                        x.ClientId != 1 &&
                        !x.Archive &&
                        (string.IsNullOrEmpty(searchText) || x.ClientName.ToLower().Contains(searchText.ToLower()) || x.AdministratorEmail.ToLower().Contains(searchText.ToLower())))
                    .Select(x => ClientDto.ClientDtoMap(x))
                    .ToListAsync();
            }
            else
            {
                var c = _context.Clients.Where(x => x.ClientId == clientId && !x.Archive).FirstOrDefault();

                if (c.ParentClient == 1) // if any client has a parent client 
                {
                    clients = await _context.Clients
                        .Where(x =>
                            x.ClientId == clientId ||
                            x.ParentClient == clientId &&
                            (bool)x.KeyEnabled &&
                            !x.Archive &&
                            (string.IsNullOrEmpty(searchText) || x.ClientName.ToLower().Contains(searchText.ToLower())))
                        .Select(x => ClientDto.ClientDtoMap(x))
                        .ToListAsync();
                }
                else
                {
                    var parent = c.ParentClient;
                    clients = await _context.Clients
                        .Where(x =>
                            x.ClientId == c.ParentClient ||
                            x.ParentClient == c.ParentClient &&
                            (bool)x.KeyEnabled &&
                            !x.Archive &&
                            (string.IsNullOrEmpty(searchText) || x.ClientName.ToLower().Contains(searchText.ToLower())))
                        .Select(x => ClientDto.ClientDtoMap(x))
                        .ToListAsync();
                }
            }

            int totalCount = clients.Count;

            if (pageSize > 0)
            {
                clients = clients
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            return (clients, totalCount);
        }

        public async Task<int> GetClientsCount(string searchText, int clientId = 0)
        {
            if (clientId == 0)
            {
                return await _context.Clients
                    .Where(x =>
                        x.ClientId != 1 &&
                        !x.Archive &&
                        (string.IsNullOrEmpty(searchText) || x.ClientName.ToLower().Contains(searchText.ToLower())))
                    .Select(x => ClientDto.ClientDtoMap(x))
                    .CountAsync();
            }
            else
            {
                var c = _context.Clients.Where(x => x.ClientId == clientId && !x.Archive).FirstOrDefault();

                if (c.ParentClient == 1) // if any client has a parent client 
                {
                    return await _context.Clients
                        .Where(x =>
                            x.ClientId == clientId ||
                            x.ParentClient == clientId &&
                            (bool)x.KeyEnabled &&
                            !x.Archive &&
                            (string.IsNullOrEmpty(searchText) || x.ClientName.ToLower().Contains(searchText.ToLower())))
                        .Select(x => ClientDto.ClientDtoMap(x))
                        .CountAsync();
                }
                else
                {
                    var parent = c.ParentClient;
                    return await _context.Clients
                        .Where(x =>
                            x.ClientId == c.ParentClient ||
                            x.ParentClient == c.ParentClient &&
                            (bool)x.KeyEnabled &&
                            !x.Archive &&
                            (string.IsNullOrEmpty(searchText) || x.ClientName.ToLower().Contains(searchText.ToLower())))
                        .Select(x => ClientDto.ClientDtoMap(x))
                        .CountAsync();
                }
            }
        }

        public async Task<ClientDto> CreateClient(ClientDto clientDto)
        {
            var client = ClientDto.ClientMapDto(clientDto);

            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            return await GetClientById(client.ClientId);
        }

        public async Task<ClientDto> GetClientById(int clientId)
        {
            var client = await _context.Clients.FindAsync(clientId);
            return ClientDto.ClientDtoMap(client);
        }

        public async Task<ClientDto> UpdateClient(int clientId, ClientDto clientDto)
        {
            var client = ClientDto.ClientMapDto(clientDto);
            var clienttoupdate = _context.Clients.FindAsync(clientId).Result;

            // by referance because the entity obj is tracked
            if (ClientDto.Merge(client, ref clienttoupdate))
            {
                _context.Entry(clienttoupdate).State = EntityState.Modified;
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await ClientExistsById(clientId))
                {
                    throw;
                }
                else
                {
                    throw;
                }
            }

            return await GetClientById(clientId);
        }

        public async Task<bool> DeleteClient(int clientId)
        {
            if (clientId == 1)
            {
                return false;
            }

            if (clientId <= 3)
            {
                return false;
            }

            if (await ClientChildrenExist(clientId))
            {
                return false;
            }

            var client = await _context.Clients
                .Where(x => !x.Archive)
                .FirstOrDefaultAsync();

            if (client == null)
            {
                return false;
            }

            if (client.ParentClient == 1)
            {
                client.Archive = true;
                _context.Entry(client).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }

            return true;
        }

        public async Task<bool> Archive(int clientId)
        {
            try
            {
                var client = await _context.Clients
                    .Where(x => x.ClientId == clientId)
                    .FirstOrDefaultAsync();

                client.Archive = true; //doing this first should prevent any other changes from being made to the client.
                client.KeyEnabled = false;
                _context.Entry(client).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                var _us = new UserService(_context);
                var userlist = await _context.PhoneUsers
                    .Where(x => x.ClientId == clientId)
                    .ToListAsync();

                foreach (var user in userlist)
                {
                    await _us.ArchivePhoneUser(user.UserId);
                }

                var qlist = await _context.Pbxqueues
                    .Where(x => x.ClientId == clientId)
                    .ToListAsync();

                _context.Pbxqueues.RemoveRange(qlist);
                await _context.SaveChangesAsync();

                var numberpoolnames = await _context.NumberPoolNames
                    .Where(x => x.ClientId == clientId)
                    .ToListAsync();

                _context.NumberPoolNames.RemoveRange(numberpoolnames);
                await _context.SaveChangesAsync();

                var numberpools = await _context.NumberPools
                    .Where(x => x.ClientId == clientId)
                    .ToListAsync();

                _context.NumberPools.RemoveRange(numberpools);
                await _context.SaveChangesAsync();

                var dialplans = await _context.DialPlans
                    .Where(x => x.ClientId == clientId)
                    .ToListAsync();

                foreach (var dp in dialplans)
                {
                    var dpms = await _context.DialPlanMembers
                        .Where(x => x.DialPlanId == dp.DialPlanId)
                        .ToListAsync();

                    _context.DialPlanMembers.RemoveRange(dpms);
                    await _context.SaveChangesAsync();
                    dpms = null;
                }

                _context.DialPlans.RemoveRange(dialplans);
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                return false;
            }

            return true;
        }

        public async Task<(bool, string)> GetPermission(LoginInfo loginInfo)
        {
            var luser = await _context.LoginUsers
                .Where(x => x.Email == loginInfo.email)
                .FirstOrDefaultAsync();

            int permissionLevel = (int)UserRole.Administrator;

            if (!AuthHelper.VerifyPassword(loginInfo.password, luser.Hash, luser.Salt))
            {
                return (false, "Invalid Password");
            }

            if (luser.AuthLevel <= permissionLevel.GetHashCode())
            {
                return (true, "User Has Permission");
            }
            else
            {
                return (false, "User Does Not Have Permission");
            }
        }

        public async Task<bool> ClientExistsById(int clientId)
        {
            if (clientId == 1)
            {
                return false;
            }

            return await _context.Clients
                .AnyAsync(e => e.ClientId == clientId && !e.Archive);
        }

        public async Task<List<DestinationType>> GetDetinationTypes()
        {
            return await Task.Run(() =>
            {
                var ret = new List<DestinationType>
                {
                    new DestinationType(DestinationTypes.Unnasigned),
                    new DestinationType(DestinationTypes.User),
                    new DestinationType(DestinationTypes.AutoAttendant),
                    new DestinationType(DestinationTypes.CallFlow)
                };
                return ret;
            });
        }

        public async Task<(List<PbxTimeZoneDto>, int)> GetAllTimeZones(int pageNumber, int pageSize, string searchText)
        {
            List<PbxTimeZoneDto> ret = new List<PbxTimeZoneDto>();
            var timezones = await _context.PbxTimeZones
                .AsNoTracking()
                .Where(x => (string.IsNullOrEmpty(searchText) || x.StandardName.ToLower().Contains(searchText.ToLower())))
                .ToListAsync();

            int totalCount = timezones.Count;

            if (pageSize > 0)
            {
                timezones = timezones
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            foreach(var timezone in timezones)
            {
                ret.Add(PbxTimeZoneDto.ToDto(timezone));
            }

            return (ret, totalCount);
        }

        private async Task<bool> ClientChildrenExist(int clientId)
        {
            return await _context.Clients
                .AnyAsync(e => e.ParentClient == clientId && !e.Archive);
        }

        private void RemoveSoundFiles(int clientId)
        {
            _ = Task.Run(async () =>
            {
                CdynePBXSoundContext sc = new CdynePBXSoundContext();
                var soundfiles = await sc.SoundFiles.Where(x => x.ClientId == clientId).ToListAsync();
                sc.SoundFiles.RemoveRange(soundfiles);
                await sc.SaveChangesAsync();
            });
        }
    }
}
