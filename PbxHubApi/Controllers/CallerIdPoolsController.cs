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
    [Route("api/[controller]")]
    [ApiController]
    public class CallerIdPoolsController : ControllerBase
    {
        private readonly CdynePBXContext _context;
        private readonly NumberRoutingService _nrs;
        private readonly ClientService _cs;

        /// <summary>
        /// Allows the user to route inbound calls based on the callerid and phone number dialed. As well as created outbound callerid pools to be used by dialplans or users.
        /// </summary>
        public CallerIdPoolsController(CdynePBXContext context)
        {
            _context = context;
            _nrs = new NumberRoutingService(_context);
            _cs = new ClientService(_context);
        }

        /// <summary>
        /// Gets the specified CallerId pool info
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<CallerIdPool>> GetCallerIdPool(int id)
        {
            return await _nrs.GetCallerIdPool(id);
        }

        /// <summary>
        /// Creates a new CallerID Pool to be used by outbound routes or users
        /// </summary>
        /// <param name="clientid"></param>
        /// <param name="pool"></param>
        /// <returns></returns>
        [HttpPost("{clientid}")]
        public async Task<ActionResult<CallerIdPool>> PostCallerIdPool(int clientid, CallerIdPool pool)
        {
            if (!_cs.ClientExists(clientid))
            {
                return NotFound("Invalid Client ID");
            }
            if (pool.ClientId != clientid)
            {
                if (pool.ClientId == 0)
                {
                    pool.ClientId = clientid;
                }
                else
                {
                    return BadRequest("Bad Client info");
                }
            }
            if (pool.PoolType == null)
            {
                return BadRequest("Must Specify a Pool Type");
            }
            if (string.IsNullOrEmpty(pool.PoolName))
            {
                return BadRequest("Must Specify a Pool Name");
            }
            return await _nrs.PostCallerIdPool(pool);
        }

        /// <summary>
        /// Allows you to change the name or type of a CallerID Pool
        /// </summary>
        /// <param name="pool"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<ActionResult<CallerIdPool>> PutCallerIdPool(int id, CallerIdPool pool)
        {
            if (!await _nrs.NumberPoolNameExists(id))
            {
                return NotFound("Pool Does not Exist");
            }

            return await _nrs.PutCallerIdPool(pool);
        }

        /// <summary>
        /// Deletes a Callerid Pool and all traces of it in the system
        /// </summary>
        /// <param name="poolid"></param>
        /// <returns></returns>
        [HttpDelete("{poolid}")]
        public async Task<ActionResult> DeleteCallerIdPool(int poolid)
        {
            if (!await _nrs.NumberPoolNameExists(poolid))
            {
                return NotFound("Pool Does not Exist");
            }

            if (await _nrs.DeleteCallerIdPool(poolid))
            {
                return NoContent();
            }
            else
            {
                return BadRequest("Unable to Delete");
            }
        }
    }
}
