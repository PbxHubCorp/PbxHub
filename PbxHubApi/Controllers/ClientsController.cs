using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHubApi.Services;
using PbxHubApi.Wrapped;
using PbxHubApi.Common.AutoAttendantModels;
using PbxHubApi.Common.DtoModels;
using PbxHubApi.Common.NumberRouteModels;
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
        private readonly QueueService _qs;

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
            _qs = new QueueService(_context);
        }

        /// <summary>
        /// Gets all clients for admin user and customer service this will return a complete list and should not be allowed for users without permission
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<List<ClientDto>>> GetList()
        {
            var clients = await _cs.GetClients();
            return Ok(new Response<List<ClientDto>>(clients));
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
                return NotFound();
            }

            var clients = await _cs.GetClients(clientId);

            return Ok(new Response<List<ClientDto>>(clients));
        }

        /// <summary>
        /// Creates a new client
        /// </summary>
        /// <param name="clientDto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<ClientDto>> Create(ClientDto clientDto)
        {
            var client = await _cs.PostClient(clientDto);

            if (client == null)
            {
                return BadRequest();
            }

            return Ok(new Response<ClientDto>(client, "New Client was Created Successfully."));
        }

        /// <summary>
        /// Gets a single clients details
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpGet("{clientId}")]
        public async Task<ActionResult<ClientDto>> Get(int clientId)
        {
            var client = await _cs.GetById(clientId);

            if (client == null)
            {
                return NotFound();
            }

            return Ok(new Response<ClientDto>(client));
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
                return BadRequest();
            }

            if (!_cs.ClientExists(clientId))
            {
                return NotFound();
            }

            var client = await _cs.PutClient(clientId, clientDto);

            return Ok(new Response<ClientDto>(client, "Client was Updated Successfully."));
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
            if (!_cs.ClientExists(clientId))
            {
                return NotFound();
            }

            return await _cs.DeleteClient(clientId) ? NoContent() : BadRequest();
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
                return NotFound();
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
                return NotFound();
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
                return NotFound();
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
            if (!_cs.ClientExists(clientId))
            {
                return NotFound();
            }

            return await _qs.GetQueues(clientId);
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
                return NotFound();
            }

            var users = await _us.GetVoicemailUsers(clientId);

            return Ok(new Response<IEnumerable<UserDto>>(users));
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
