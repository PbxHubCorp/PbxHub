using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PbxHubApi.Common.AutoAttendantModels;
using PbxHubApi.Common.DtoModels;
using PbxHubApi.Common.NumberRouteModels;
using PbxHubApi.Services;
using PbxHubApi.Wrapped;
using PbxHubApi.Common.SharedModels;
using PbxHubApi.Common.UserModels;
using PbxHubApi.Common.CallFlowModels;
using PbxHubApi.Models.Contexts;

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
        /// Gets all clients for admin user and customer service this will return a complete list and should not be allowed for users without permission
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClientDto>>> GetList()
        {
            //AUTH: ADMINS AND CUSTOMER SERVICE ONLY
            var clients = await _context.Clients.Where(x => x.ClientId != 1 && !x.Archive).Select(x => ClientDto.ClientDtoMap(x)).ToListAsync();
            return Ok(new Response<IEnumerable<ClientDto>>(clients, "Get the Clients List successful"));
        }

        /// <summary>
        /// Returns all of the Clients that are part of the same account
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpGet("Clients/{clientId}")]
        public async Task<ActionResult<IEnumerable<ClientDto>>> GetClients(int clientId)
        {
            //(based on client parentid column)
            if (!_cs.ClientExists(clientId))
            {
                return NotFound(new Response<IEnumerable<ClientDto>>("Client Not Found"));
            }

            var c = _context.Clients.Where(x => x.ClientId == clientId && !x.Archive).FirstOrDefault();
            
            if (c.ParentClient == 1) // if any client has a parent client 
            {
                var clients = await _context.Clients.Where(x => x.ClientId == clientId || x.ParentClient == clientId && (bool)x.KeyEnabled && !x.Archive).Select(x => ClientDto.ClientDtoMap(x)).ToListAsync();
                return Ok(new Response<IEnumerable<ClientDto>>(clients, "Get the Clients List successful"));
            }
            else
            {
                var parent = c.ParentClient;
                var clients = await _context.Clients.Where(x => x.ClientId == c.ParentClient || x.ParentClient == c.ParentClient && (bool)x.KeyEnabled && !x.Archive).Select(x => ClientDto.ClientDtoMap(x)).ToListAsync();
                return Ok(new Response<IEnumerable<ClientDto>>(clients, "Get the Clients List successful"));
            }
        }

        /// <summary>
        /// Creates a new client
        /// </summary>
        /// <param name="clientDto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<ClientDto>> Create(ClientDto clientDto)
        {
            var client = ClientDto.ClientMapDto(clientDto);
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();
            var createdclient = await _context.Clients.FindAsync(client.ClientId);
            return Ok(new Response<ClientDto>(ClientDto.ClientDtoMap(createdclient), "Create the client successful"));
        }

        /// <summary>
        /// Gets a single clients details
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpGet("{clientId}")]
        public async Task<ActionResult<ClientDto>> Get(int clientId)
        {
            var client = await _context.Clients.FindAsync(clientId);

            if (client == null)
            {
                return NotFound(new Response<ClientDto>("Client Not Found"));
            }

            return Ok(new Response<ClientDto>(ClientDto.ClientDtoMap(client), "Get the Client successful"));
        }

        /// <summary>
        /// Edits a clients details
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="clientDto"></param>
        /// <returns></returns>
        [HttpPut("{clientId}")]
        public async Task<ActionResult<ClientDto>> Update(int clientId, ClientDto clientDto)
        {
            if (clientId != clientDto.ClientId)
            {
                return BadRequest(new Response<ClientDto>("The Bad Request"));
            }

            if (!_cs.ClientExists(clientId))
            {
                return NotFound(new Response<ClientDto>("Client Not Found"));
            }

            var client = ClientDto.ClientMapDto(clientDto);
            var clienttoupdate = _context.Clients.FindAsync(clientId).Result;
            // by referance because the entity obj is tracked
            if (ClientDto.Merge(client, ref clienttoupdate))
            {
                _context.Entry(clienttoupdate).State = EntityState.Modified;
            }
            else
            {
                return BadRequest(new Response<ClientDto>("The Bad Request"));
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_cs.ClientExists(clientId))
                {
                    return NotFound(new Response<ClientDto>("Client Not Found"));
                }
                else
                {
                    throw;
                }
            }

            var savedClient = await _context.Clients.FindAsync(clientId);
            return Ok(new Response<ClientDto>(ClientDto.ClientDtoMap(savedClient), "Update the Client successful"));
        }

        /// <summary>
        /// Archives a client
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="login"></param>
        /// <returns></returns>
        [HttpDelete("{clientId}")]
        public async Task<IActionResult> Delete(int clientId, LoginInfo login)
        {
            //FIXTHIS 1 : Need to Finish the archiving for all tables _cs.Archive()
            if (clientId == 1)
            {
                return BadRequest(new Response<ClientDto>("ClientId cant be 1"));
            }

            if (clientId <= 3)
            {
                return NotFound(new Response<ClientDto>("Demo Accounts"));
            }

            if (_cs.ClientChildrenExist(clientId))
            {
                return BadRequest(new Response<ClientDto>("Client Has Active Children Accounts"));
            }

            var client = await _context.Clients.Where(x => !x.Archive).FirstOrDefaultAsync();
            if (client == null)
            {
                return NotFound(new Response<ClientDto>("Client Not Found"));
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
        /// Gets all AutoAttendants for the specified client.
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpGet("AutoAttendants/{clientId}")]
        public async Task<ActionResult<List<AutoAttendant>>> GetAutoAttendants(int clientId)
        {
            if (!_cs.ClientExists(clientId)) //AUTH: Check auth user has permission to manage this client and apply to every method that has client id
            {
                return NotFound("Client Not Found");
            }

            if (!_aas.AutoAttendantExistsByClientId(clientId))
            {
                return new List<AutoAttendant>();
            }

            return await _aas.GetAllByClientId(clientId);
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

        /// <summary>
        ///  Gets all CallFlows for the specified client.
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpGet("CallFlows/{clientId}")]
        public async Task<ActionResult<IEnumerable<CallFlow>>> GetCallFlows(int clientId)
        {
            if (!_cs.ClientExists(clientId))
            {
                return NotFound("Client Not Found");
            }

            return await _cfs.GetCallFlowsByClientId(clientId);
        }

        /// <summary>
        /// Gets all number routes for the specified client.
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpGet("NumberRoutes/{clientId}")]
        public async Task<ActionResult<IEnumerable<NumberRoute>>> GetNumberRoutes(int clientId)
        {
            if (!_cs.ClientExists(clientId))
            {
                return NotFound();
            }

            return await _nrs.GetNumberRoutes(clientId);
        }

        /// <summary>
        /// Gets all Queues for the specified client
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpGet("Queues/{clientId}")]
        public async Task<ActionResult<IEnumerable<QueueDto>>> GetQueues(int clientId)
        {
            var ret = new List<QueueDto>();
            var queues = await _context.Pbxqueues.Where(x => x.ClientId == clientId).ToListAsync();
            foreach (var q in queues)
            {
                var toadd = QueueDto.ToDto(q);
                toadd.QueueType = await _context.QueueTypes.FindAsync(q.QueueTypeId);
                ret.Add(toadd);
            }
            return ret;
        }

        /// <summary>
        ///  Gets all users for the specified client.
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpGet("Users/{clientId}")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetPhoneUsers(int clientId)
        {
            if (!_cs.ClientExists(clientId))
            {
                return NotFound("Client Not Found");
            }

            return await _us.GetPhoneUsers(clientId);
        }

        /// <summary>
        /// Gets all users with voicemail enabled for the specified client.
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpGet("VoicemailUsers/{clientId}")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetVoicemailUsers(int clientId)
        {
            if (!_cs.ClientExists(clientId))
            {
                return NotFound(new Response<IEnumerable<UserDto>>("Client Not Found"));
            }

            var users = await _us.GetVoicemailUsers(clientId);
            return Ok(new Response<IEnumerable<UserDto>>(users, "Get Users Successful"));
        }

        /// <summary>
        /// This is the destination types that were made for auto attendant and should be refactored as such eventually
        /// </summary>
        /// <param name="clientid"></param>
        /// <returns></returns>
        [HttpGet("DestinationTypes/{clientid}")]
        public async Task<ActionResult<List<DestinationType>>> DestinationTypes(int clientid)
        {
            var destinationTypes = await _cs.GetDetinationTypes();
            return Ok(new Response<List<DestinationType>>(destinationTypes, "Get DestinationTypes Successful"));
        }
    }
}
