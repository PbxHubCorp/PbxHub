using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PbxHubApi.Common.AutoAttendantModels;
using PbxHubApi.Common.Databases.Microsoft.Pbx.Data;
using PbxHubApi.Common.Dto;
using PbxHubApi.Common.NumberRouteModels;
using PbxHubApi.Common.Services;
using PbxHubApi.Common.SharedModels;
using PbxHubApi.Common.UserModels;
using PbxHubApi.Common.CallFlowModels;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace PbxHubApi.Controllers
{
    //[Authorize]
    /// <summary>
    /// Client controller is used to control the client settings as well get complete lists of most objects for each client.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class ClientsController : ControllerBase
    {
        private readonly CdynePBXContext _context;
        private readonly ClientService _cs;
        private readonly UserService _us;
        private readonly NumberRoutingService _nrs;
        private readonly AutoAttendantService _aas;
        private readonly CallFlowService _cfs;

        /// <summary>
        /// Client controller is used to control the client settings as well get complete lists of most objects for each client.
        /// </summary>
        public ClientsController(CdynePBXContext context)
        {
            _context = context;
            _cs = new ClientService(_context);
            _us = new UserService(_context);
            _nrs = new NumberRoutingService(_context);
            _aas = new AutoAttendantService(_context);
            _cfs = new CallFlowService(_context);
        }

        /// <summary>
        /// Gets all number routes for the specified client.
        /// </summary>
        /// <param name="clientid"></param>
        /// <returns></returns>
        [HttpGet("NumberRoutes/{clientid}")]
        public async Task<ActionResult<IEnumerable<NumberRoute>>> GetNumberRoutes(int clientid)
        {
            if (!_cs.ClientExists(clientid))
            {
                return NotFound();
            }

            return await _nrs.GetNumberRoutes(clientid);
        }

        /// <summary>
        /// Gets all AutoAttendants for the specified client.
        /// </summary>
        /// <param name="clientid"></param>
        /// <returns></returns>
        [HttpGet("AutoAttendants/{clientid}")]
        public async Task<ActionResult<List<AutoAttendant>>> GetAutoAttendants(int clientid)
        {
            if (!_cs.ClientExists(clientid)) //AUTH: Check auth user has permission to manage this client and apply to every method that has client id
            {
                return NotFound("Client Not Found");
            }

            if (!_aas.AutoAttendantExistsByClientId(clientid))
            {
                return new List<AutoAttendant>();
            }

            return await _aas.GetAllByClientId(clientid);
        }

        /// <summary>
        /// Gets all users with voicemail enabled for the specified client.
        /// </summary>
        /// <param name="clientid"></param>
        /// <returns></returns>
        [HttpGet("VoicemailUsers/{clientid}")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetVoicemailUsers(int clientid)
        {
            if (!_cs.ClientExists(clientid))
            {
                return NotFound("Client Not Found");
            }

            return await _us.GetVoicemailUsers(clientid);
        }

        /// <summary>
        ///  Gets all users for the specified client.
        /// </summary>
        /// <param name="clientid"></param>
        /// <returns></returns>
        [HttpGet("Users/{clientid}")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetPhoneUsers(int clientid)
        {
            if (!_cs.ClientExists(clientid))
            {
                return NotFound("Client Not Found");
            }

            return await _us.GetPhoneUsers(clientid);
        }

        /// <summary>
        ///  Gets all CallFlows for the specified client.
        /// </summary>
        /// <param name="clientid"></param>
        /// <returns></returns>
        [HttpGet("CallFlows/{clientid}")]
        public async Task<ActionResult<IEnumerable<CallFlow>>> GetCallFlows(int clientid)
        {
            if (!_cs.ClientExists(clientid))
            {
                return NotFound("Client Not Found");
            }

            return await _cfs.GetCallFlowsByClientId(clientid);
        }

        /// <summary>
        /// Adds a user for the specifed client
        /// </summary>
        /// <param name="clientid"></param>
        /// <param name="phoneUserdto"></param>
        /// <returns></returns>
        // Duplicate of the method in user controller
        [HttpPost("Users/{clientid}")]
        public async Task<ActionResult<UserDto>> AddUser(int clientid, UserDto phoneUserdto)
        {
            if (!_cs.ClientExists(clientid)) //AUTH Check that the authinticated user has permission to manage this client
            {
                return NotFound("Client Not Found");
            }

            return await _us.PostPhoneUser(clientid, phoneUserdto);
        }

        //[HttpGet("GetPhoneNumbers/{clientid}")]
        //public async Task<ActionResult<IEnumerable<PhoneNumberDto>>> GetPhoneNumbers(int clientid)
        //{
        //    return await _context.NumberPools.Where(x => x.ClientId == clientid).Select(x => PhoneNumberDto.ToDto(x)).ToListAsync();
        //}

        /// <summary>
        /// Gets all Queues for the specified client
        /// </summary>
        /// <param name="clientid"></param>
        /// <returns></returns>
        [HttpGet("Queues/{clientid}")]
        public async Task<ActionResult<IEnumerable<QueueDto>>> GetQueues(int clientid)
        {
            var ret = new List<QueueDto>();
            var queues = await _context.Pbxqueues.Where(x => x.ClientId == clientid).ToListAsync();
            foreach (var q in queues)
            {
                var toadd = QueueDto.ToDto(q);
                toadd.QueueType = await _context.QueueTypes.FindAsync(q.QueueTypeId);
                ret.Add(toadd);
            }
            return ret;
        }

        /// <summary>
        /// Gets all clients for admin user and customer service this will return a complete list and should not be allowed for users without permission
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClientDto>>> GetClients()
        {
            //AUTH: ADMINS AND CUSTOMER SERVICE ONLY
            return await _context.Clients.Where(x => x.ClientId != 1 && !x.Archive).Select(x => ClientDto.ClientDtoMap(x)).ToListAsync();
        }

        /// <summary>
        /// Returns all of the Clients that are part of the same account
        /// </summary>
        /// <param name="clientid"></param>
        /// <returns></returns>
        [HttpGet("Clients/{clientid}")]
        public async Task<ActionResult<IEnumerable<ClientDto>>> GetClientsById(int clientid)
        {
            //(based on client parentid column)
            if (!_cs.ClientExists(clientid))
            {
                return NotFound("Client Not Found");
            }

            var c = _context.Clients.Where(x => x.ClientId == clientid && !x.Archive).FirstOrDefault();

            if (c.ParentClient == 1) // if any client has a parent client 
            {
                return await _context.Clients.Where(x => x.ClientId == clientid || x.ParentClient == clientid && (bool)x.KeyEnabled && !x.Archive).Select(x => ClientDto.ClientDtoMap(x)).ToListAsync();
            }
            else
            {
                var parent = c.ParentClient;
                return await _context.Clients.Where(x => x.ClientId == c.ParentClient || x.ParentClient == c.ParentClient && (bool)x.KeyEnabled && !x.Archive).Select(x => ClientDto.ClientDtoMap(x)).ToListAsync();
            }
        }

        /// <summary>
        /// Gets a single clients details
        /// </summary>
        /// <param name="clientid"></param>
        /// <returns></returns>
        [HttpGet("{clientid}")]
        public async Task<ActionResult<ClientDto>> GetClient(int clientid)
        {
            var client = await _context.Clients.FindAsync(clientid);

            if (client == null)
            {
                return NotFound("Client Not Found");
            }
           
            return ClientDto.ClientDtoMap(client);
        }

        /// <summary>
        /// Edits a clients details
        /// </summary>
        /// <param name="clientid"></param>
        /// <param name="clientdto"></param>
        /// <returns></returns>
        [HttpPut("{clientid}")]
        public async Task<IActionResult> PutClient(int clientid, ClientDto clientdto)
        {
            if (clientid != clientdto.ClientId)
            {
                return BadRequest();
            }

            if (!_cs.ClientExists(clientid))
            {
                return NotFound("Client Not Found");
            }

            var client = ClientDto.ClientMapDto(clientdto);
            var clienttoupdate = _context.Clients.FindAsync(clientid).Result;
            // by referance because the entity obj is tracked
            if (ClientDto.Merge(client, ref clienttoupdate))
            {
                _context.Entry(clienttoupdate).State = EntityState.Modified;
            }
            else
            {
                return BadRequest();
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_cs.ClientExists(clientid))
                {
                    return NotFound("Client Not Found");
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        /// <summary>
        /// Creates a new client
        /// </summary>
        /// <param name="clientdto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<ClientDto>> PostClient(ClientDto clientdto)
        {
            var client = ClientDto.ClientMapDto(clientdto);
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();
            return CreatedAtAction(Url.Action("GetClient", "ClientController"), new { id = client.ClientId }, ClientDto.ClientDtoMap(client));
        }

        /// <summary>
        /// Archives a client
        /// </summary>
        /// <param name="id"></param>
        /// <param name="login"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClient(int id, LoginInfo login)
        {
            //FIXTHIS 1 : Need to Finish the archiving for all tables _cs.Archive()
            if (id == 1)
            {
                return BadRequest("id cant be 1");
            }

            if (id <= 3)
            {
                return NotFound("demo accounts");
            }

            if (_cs.ClientChildrenExist(id))
            {
                return BadRequest("Client Has Active Children Accounts");
            }

            var client = await _context.Clients.Where(x => !x.Archive).FirstOrDefaultAsync();
            if (client == null)
            {
                return NotFound("Client Not Found");
            }

            if (client.ParentClient == 1)
            {
                client.Archive = true;
                _context.Entry(client).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }

            return NoContent();
        }

        /// <summary>
        /// This is the destination types that were made for auto attendant and should be refactored as such eventually
        /// </summary>
        /// <param name="clientid"></param>
        /// <returns></returns>
        [HttpGet("DestinationTypes/{clientid}")]
        public async Task<ActionResult<List<DestinationType>>> DestinationTypes(int clientid)
        {
            return await _cs.GetDetinationTypes();
        }

        /// <summary>
        /// Gets all CallerId Pools for the specified client
        /// </summary>
        /// <param name="clientid"></param>
        /// <returns></returns>
        [HttpGet("CallerIdPools/{clientid}")]
        public async Task<ActionResult<IEnumerable<CallerIdPool>>> GetCallerIdPools(int clientid)
        {
            if (!_cs.ClientExists(clientid)) //AUTH Check that the authinticated user has permission to manage this client
            {
                return NotFound("Client Not Found");
            }

            return await _nrs.GetAllCallerIdPools(clientid);
        }            
    }
}
