using Microsoft.AspNetCore.Mvc;
using PbxHubApi.Common.Databases.Microsoft.Pbx.Data;
using PbxHubApi.Common.Databases.Microsoft.Pbx.Models;
using PbxHubApi.Common.NumberRouteModels;
using PbxHubApi.Common.Services;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Allows the user to route inbound calls based on the callerid and phone number dialed. As well as created outbound callerid pools to be used by dialplans or users.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class NumberRoutesController : ControllerBase
    {
        private readonly CdynePBXContext _context;
        private readonly NumberRoutingService _nrs;
        private readonly ClientService _cs;

        /// <summary>
        /// Allows the user to route inbound calls based on the callerid and phone number dialed. As well as created outbound callerid pools to be used by dialplans or users.
        /// </summary>
        public NumberRoutesController(CdynePBXContext context)
        {
            _context = context;
            _nrs = new NumberRoutingService(_context);
            _cs = new ClientService(_context);
        }

        /// <summary>
        /// Gets a single number route by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<NumberRoute>> GetNumberRoute(int id) => await _nrs.NumberPoolExists(id) ? await _nrs.GetNumberRoute(id) : NotFound("Number Pool Not Found");
        
        /// <summary>
        /// Adds a number route to the system
        /// </summary>
        /// <param name="clientid"></param>
        /// <param name="nr"></param>
        /// <returns></returns>
        [HttpPost("{clientid}")]
        public async Task<ActionResult<NumberRoute>> PostNumberRoute(int clientid, NumberRoute nr)
        {

            if (nr.NumberRouteId > 0)
            {
                BadRequest("can't post with an ID");
            }

            if (!_cs.ClientExists(clientid))
            {
                return NotFound();
            }

            if (nr.UserFirst != null)
            {
                if (nr.UserFirst.id == 0)
                {
                    nr.UserFirst = null;
                }
            }

            if (nr.Destination != null)
            {
                if (nr.Destination.id == 0)
                {
                    nr.Destination = null;
                }
            }

            if (nr.CallerIdPool != null)
            {
                if (nr.CallerIdPool.PoolId == 0)
                {
                    nr.CallerIdPool = null;
                }
            }

            return await _nrs.AddNumberPool(clientid, nr);
        }

        /// <summary>
        /// Deletes a number route from the system
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!await _nrs.NumberPoolExists(id))
            {
                return NotFound("Number Route Does Not Exist");
            }

            if (id <= 6)
            {
                return NotFound("You can't delete the first 6 id's because they are examples for now");
            }

            return await _nrs.DeleteNumberPool(id) ? NoContent() : BadRequest("Could Not Delete");
        }

        /// <summary>
        /// Changes a number route that already exits
        /// </summary>
        /// <param name="numberrouteid"></param>
        /// <param name="nr"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<ActionResult<NumberRoute>> Edit(int id, NumberRoute nr)
        {
            if (!await _nrs.NumberPoolExists(id))
            {
                return NotFound("Number Route Does Not Exist");
            }
            if (nr.UserFirst != null)
            {
                if (nr.UserFirst.id == 0)
                {
                    nr.UserFirst = null;
                }
            }

            if (nr.Destination != null)
            {
                if (nr.Destination.id == 0)
                {
                    nr.Destination = null;
                }
            }

            if (nr.CallerIdPool != null)
            {
                if (nr.CallerIdPool.PoolId == 0)
                {
                    nr.CallerIdPool = null;
                }
            }

            var (message, saved, ret) = await _nrs.EditNumberPool((int)nr.ClientId, nr);

            return saved ? ret : BadRequest(message);
        }

        /// <summary>
        /// Returns a list of Phone Numbers that the client is allowed to route in Phone Number Routing
        /// </summary>
        /// <param name="clientid"></param>
        /// <returns></returns>
        [HttpGet("EligiblePhoneNumbers/{clientid}")]
        public async Task<ActionResult<IEnumerable<PhoneNumber>>> GetClientPhoneNumbers(int clientid) => _cs.ClientExists(clientid) ? await _nrs.GetClientPhoneNumbers(clientid) : NotFound("Invalid Client ID");
        
        /// <summary>
        /// Gets CallerId Pool Types
        /// </summary>
        /// <returns></returns>
        [HttpGet("CallerIdPoolTypes")]
        public async Task<ActionResult<IEnumerable<PoolType>>> GetCallerIdPoolTypes() => await _nrs.GetCallerIdPoolTypes();

        private string GetRemoteIpAddress() => HttpContext.Connection.RemoteIpAddress.ToString();
    }
}
