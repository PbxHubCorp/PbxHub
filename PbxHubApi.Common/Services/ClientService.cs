using PbxHubApi.Common.Databases.Microsoft.Pbx.Data;
using PbxHubApi.Common.Databases.Microsoft.Pbx.Models;
using PbxHubApi.Common.Dto;
using PbxHubApi.Common.SharedModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PbxHubApi.Common.Services
{

    public interface IClientService
    {
        bool ClientExists(int id);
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

       
        //public async Task<ClientDto> PostClient(ClientDto clientdto)
        //{
        //    var client = ClientDto.ClientMapDto(clientdto);
        //    _context.Clients.Add(client);
        //    await _context.SaveChangesAsync();

        //    if (client.ClientId != 0)
        //    {
        //        var _aas = new AutoAttendantService(_context);
        //        var aa = await _aas.CreateAutoAttendant(await _aas.GetTemplate(client.ClientId));
        //        await _context.SaveChangesAsync();
        //    }

        //    //var _us = new UserService(_context);

        //    //var user = new UserDto();
        //    //user.Email = client.AdministratorEmail;
        //    //user.AuthLevel = 3; // Customer Admin
        //    //user.CallerIdname = client.ClientName;
        //    //user.FirstName = "New";
        //    //user.LastName = "User";
        //    //user.LicenseType = 0; // None
        //    //user.Enabled = false;
        //    //user.ClientId = client.ClientId;
        //    //_us.PostPhoneUser(clientid, );



        //    return CreatedAtAction(Url.Action("GetClient", "ClientController"), new { id = client.ClientId }, ClientDto.ClientDtoMap(client));
        //}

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
            return _context.Clients.Any(e => e.ParentClient == id && !e.Archive);
        }

    }
}




