using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHubApi.Models.Contexts;
using PbxHubApi.Common.DtoModels;
using PbxHubApi.Common.SharedModels;
using PbxHubApi.Common.UserModels;

namespace PbxHubApi.Services
{
    public interface IClientService
    {
        Task<(bool error, string message)> Archive(int cid, LoginInfo loginInfo);
        Task<List<ClientDto>> GetClients(int pageNumber, int pageSize, int clientId = 0);
        Task<int> GetTotalClients(int clientId = 0);
        Task<ClientDto> PostClient(ClientDto clientDto);
        Task<ClientDto> GetById(int clientId);
        Task<ClientDto> PutClient(int clientId, ClientDto clientDto);
        Task<bool> DeleteClient(int clientId);
        Task<List<DestinationType>> GetDetinationTypes();
        bool ClientExists(int id);
        bool ClientChildrenExist(int id);
    }

    public class ClientService : IClientService
    {
        private readonly CdynePBXContext _context;

        public ClientService(CdynePBXContext context)
        {
            _context = context;
        }

        public async Task<(bool error, string message)> Archive(int cid, LoginInfo loginInfo)
        {
            try
            {
                string message = "";
                
                if (!AuthService.CheckPermissions(loginInfo, 1, _context, out message))
                {
                    return (false, message);
                }

                var client = await _context.Clients
                    .Where(x => x.ClientId == cid)
                    .FirstOrDefaultAsync();

                client.Archive = true; //doing this first should prevent any other changes from being made to the client.
                client.KeyEnabled = false;
                _context.Entry(client).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                var _us = new UserService(_context);
                var userlist = await _context.PhoneUsers
                    .Where(x => x.ClientId == cid)
                    .ToListAsync();

                foreach (var user in userlist)
                {
                    await _us.ArchivePhoneUser(user.UserId);
                }

                var qlist = await _context.Pbxqueues
                    .Where(x => x.ClientId == cid)
                    .ToListAsync();

                _context.Pbxqueues.RemoveRange(qlist);
                await _context.SaveChangesAsync();

                var numberpoolnames = await _context.NumberPoolNames
                    .Where(x => x.ClientId == cid)
                    .ToListAsync();

                _context.NumberPoolNames.RemoveRange(numberpoolnames);
                await _context.SaveChangesAsync();

                var numberpools = await _context.NumberPools
                    .Where(x => x.ClientId == cid)
                    .ToListAsync();

                _context.NumberPools.RemoveRange(numberpools);
                await _context.SaveChangesAsync();

                var dialplans = await _context.DialPlans
                    .Where(x => x.ClientId == cid)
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
                return (false, "Database Error");
            }

            return (true,"Client was Archived Succssfully.");
        }

        public void RemoveSoundFiles(int cid)
        {
            _ = Task.Run(async () => 
            {
                CdynePBXSoundContext sc = new CdynePBXSoundContext();
                var soundfiles = await sc.SoundFiles.Where(x => x.ClientId == cid).ToListAsync();
                sc.SoundFiles.RemoveRange(soundfiles);
                await sc.SaveChangesAsync();
            });
        }

        public async Task<List<ClientDto>> GetClients(int pageNumber, int pageSize, int clientId = 0)
        {
            List<ClientDto> clients = new List<ClientDto>();

            if (clientId == 0)
            {
                clients = await _context.Clients
                    .Where(x => x.ClientId != 1 && !x.Archive)
                    .Select(x => ClientDto.ClientDtoMap(x))
                    .ToListAsync();
            }
            else
            {
                var c = _context.Clients.Where(x => x.ClientId == clientId && !x.Archive).FirstOrDefault();

                if (c.ParentClient == 1) // if any client has a parent client 
                {
                    clients = await _context.Clients
                        .Where(x => x.ClientId == clientId || x.ParentClient == clientId && (bool)x.KeyEnabled && !x.Archive)
                        .Select(x => ClientDto.ClientDtoMap(x))
                        .ToListAsync();
                }
                else
                {
                    var parent = c.ParentClient;
                    clients = await _context.Clients
                        .Where(x => x.ClientId == c.ParentClient || x.ParentClient == c.ParentClient && (bool)x.KeyEnabled && !x.Archive)
                        .Select(x => ClientDto.ClientDtoMap(x))
                        .ToListAsync();
                }
            }

            if (pageSize > 0)
            {
                return clients
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }
            else
            {
                return clients;
            }
        }

        public async Task<int> GetTotalClients(int clientId = 0)
        {
            if (clientId == 0)
            {
                return await _context.Clients
                    .Where(x => x.ClientId != 1 && !x.Archive)
                    .Select(x => ClientDto.ClientDtoMap(x))
                    .CountAsync();
            }
            else
            {
                var c = _context.Clients.Where(x => x.ClientId == clientId && !x.Archive).FirstOrDefault();

                if (c.ParentClient == 1) // if any client has a parent client 
                {
                    return await _context.Clients
                        .Where(x => x.ClientId == clientId || x.ParentClient == clientId && (bool)x.KeyEnabled && !x.Archive)
                        .Select(x => ClientDto.ClientDtoMap(x))
                        .CountAsync();
                }
                else
                {
                    var parent = c.ParentClient;
                    return await _context.Clients
                        .Where(x => x.ClientId == c.ParentClient || x.ParentClient == c.ParentClient && (bool)x.KeyEnabled && !x.Archive)
                        .Select(x => ClientDto.ClientDtoMap(x))
                        .CountAsync();
                }
            }
        }

        public async Task<ClientDto> PostClient(ClientDto clientDto)
        {
            var client = ClientDto.ClientMapDto(clientDto);

            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            return await GetById(client.ClientId);
        }

        public async Task<ClientDto> GetById(int clientId)
        {
            var client = await _context.Clients.FindAsync(clientId);
            return ClientDto.ClientDtoMap(client);
        }

        public async Task<ClientDto> PutClient(int clientId, ClientDto clientDto)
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
                if (!ClientExists(clientId))
                {
                    throw;
                }
                else
                {
                    throw;
                }
            }

            return await GetById(clientId);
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

            if (ClientChildrenExist(clientId))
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

        public bool ClientExists(int id)
        {
            if (id == 1)
            {
                return false;
            }
            return _context.Clients.Any(e => e.ClientId == id && !e.Archive);
        }

        public bool ClientChildrenExist(int id)
        {
            return _context.Clients.Any(e => e.ParentClient == id && !e.Archive);
        }
    }
}
