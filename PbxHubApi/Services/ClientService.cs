using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHubApi.Helpers;
using PbxHubApi.Common.ClientModels;
using PbxHubApi.Common.AuthModels;
using PbxHubApi.Common.Constants;
using PbxHubApi.Common.SharedModels;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Services
{
    public interface IClientService
    {
        Task<(List<ClientDto>, int)> GetClients(int pageNumber, int pageSize, string searchText, int clientId = 0);
        Task<ClientDto> CreateClient(ClientDto clientDto);
        Task<ClientDto> GetClientById(int clientId);
        Task<ClientDto> UpdateClient(int clientId, ClientDto clientDto);
        Task<bool> Archive(int clientId, IUserService us);
        Task<(bool, string)> GetPermission(LoginInfo loginInfo);
        Task<bool> ClientExistsById(int clientId);
        Task<List<DestinationType>> GetDestinationTypes();
        Task<(List<PbxTimeZoneDto>, int)> GetAllTimeZones(int pageNumber, int pageSize, string searchText);
        Task<bool> CheckForTts(int clientId);
    }

    public class ClientService : IClientService
    {
        private readonly SCdynePBXContext _context;

        public ClientService(SCdynePBXContext context)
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
                    .Select(x => ClientDto.ToDto(x))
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
                        .Select(x => ClientDto.ToDto(x))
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
                        .Select(x => ClientDto.ToDto(x))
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

        public async Task<ClientDto> CreateClient(ClientDto clientDto)
        {
            try
            {
                var client = ClientDto.FromDto(clientDto);

                _context.Clients.Add(client);
                await _context.SaveChangesAsync();

                return await GetClientById(client.ClientId);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<ClientDto> GetClientById(int clientId)
        {
            var client = await _context.Clients.FindAsync(clientId);

            if (client == null)
            {
                return null;
            }

            return ClientDto.ToDto(client);
        }

        public async Task<ClientDto> UpdateClient(int clientId, ClientDto clientDto)
        {
            try
            {
                var client = ClientDto.FromDto(clientDto);
                var clienttoupdate = _context.Clients.FindAsync(clientId).Result;
                
                //do work for client feature changes
                await HandleClientFeatureChangesAsync(client);

                // by reference because the entity obj is tracked
                if (ClientDto.Merge(client, ref clienttoupdate))
                {
                    _context.Entry(clienttoupdate).State = EntityState.Modified;
                }
                await _context.SaveChangesAsync();
                return await GetClientById(clientId);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }
        
        public async Task<bool> Archive(int clientId, IUserService us)
        {
            try
            {
                var client = await _context.Clients
                    .Where(x => x.ClientId == clientId)
                    .FirstOrDefaultAsync();

                if (client.ParentClient == 1)
                {
                    //Check for Children
                    var children = await _context.Clients
                        .Where(x => x.ParentClient == clientId)
                        .ToListAsync();

                    if (children.Count > 0)
                    {
                        //Cant archive a client that has Children accounts
                        return false;
                    }

                }
                
                client.Archive = true; //doing this first should prevent any other changes from being made to the client.
                client.KeyEnabled = false;
                _context.Entry(client).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                
                var userlist = await _context.PhoneUsers
                    .Where(x => x.ClientId == clientId)
                    .ToListAsync();

                foreach (var user in userlist)
                {
                    await us.ArchivePhoneUser(user.UserId);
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
            catch (DbUpdateConcurrencyException)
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

        public async Task<List<DestinationType>> GetDestinationTypes()
        {
            return await Task.Run(() =>
            {
                var ret = new List<DestinationType>
                {
                    new DestinationType(DestinationTypes.Unassigned),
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

        public async Task<bool> CheckForTts(int clientId)
        {
            var dialplanids = await _context.DialPlans
                .Where(x => x.ClientId == clientId
                && x.Type != (int)DialplanType.Custom)
                .Select(x => x.DialPlanId)
                .ToListAsync();

            if (dialplanids?.Count > 0)
            {
                var dialplanmembers = await _context.DialPlanMembers
                    .Where(x => dialplanids.Contains(x.DialPlanId) 
                    && x.ApplicationId == (int)Applications.Sound_PlayTTS)
                    .ToListAsync();
                return dialplanmembers.Count > 0;
            }

            return false;
        }

        private async Task HandleClientFeatureChangesAsync(Client client)
        {
            //Call Recording feature is disabled - disable for client users
            if (client.CallRecording.HasValue && !client.CallRecording.Value)
            {
                var clientUsers = await _context.PhoneUsers
                    .Where(u => u.ClientId == client.ClientId &&
                                u.MonitorCalls.HasValue && u.MonitorCalls.Value)
                    .ToListAsync();

                foreach (var user in clientUsers)
                {
                    user.MonitorCalls = false;
                }
            }
        }
    }
}
