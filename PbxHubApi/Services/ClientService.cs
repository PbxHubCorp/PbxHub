using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHubApi.Models.Contexts;
using PbxHubApi.Common.DtoModels;
using PbxHubApi.Common.SharedModels;

namespace PbxHubApi.Services
{
    public interface IClientService
    {
        Task<(bool error, string message)> Archive(ClientDto clientdto);
        Task<List<ClientDto>> GetClients(int clientId = 0);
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

        public async Task<(bool error, string message)> Archive(ClientDto clientdto)
        {
            var _qs = new QueueService(_context);
            var _us = new QueueService(_context);
            var _nrs = new NumberRoutingService(_context);
            return (false, "");
        }

        public async Task<List<ClientDto>> GetClients(int clientId = 0)
        {
            if (clientId == 0)
            {
                return await _context.Clients
                    .Where(x => x.ClientId != 1 && !x.Archive)
                    .Select(x => ClientDto.ClientDtoMap(x))
                    .ToListAsync();
            }
            else
            {
                var c = _context.Clients.Where(x => x.ClientId == clientId && !x.Archive).FirstOrDefault();

                if (c.ParentClient == 1) // if any client has a parent client 
                {
                    return await _context.Clients
                        .Where(x => x.ClientId == clientId || x.ParentClient == clientId && (bool)x.KeyEnabled && !x.Archive)
                        .Select(x => ClientDto.ClientDtoMap(x))
                        .ToListAsync();
                }
                else
                {
                    var parent = c.ParentClient;
                    return await _context.Clients
                        .Where(x => x.ClientId == c.ParentClient || x.ParentClient == c.ParentClient && (bool)x.KeyEnabled && !x.Archive)
                        .Select(x => ClientDto.ClientDtoMap(x))
                        .ToListAsync();
                }
            }

            return new List<ClientDto>();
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
            return _context.Clients.Any(e => e.ClientId == id);
        }

        public bool ClientChildrenExist(int id)
        {         
            return _context.Clients
                .Any(e => e.ParentClient == id && !e.Archive);
        }
    }
}
