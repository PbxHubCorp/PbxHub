using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;
using PbxHubApi.Services;
using PbxHubApi.Wrapped;
using PbxHubApi.Common.NumberRouteModels;
using PbxHubApi.Models.Contexts;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Enables the user to create change and delete CallerIdPool for their system
    /// </summary>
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
        /// Creates a new CallerID Pool to be used by outbound routes or users
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="pool"></param>
        /// <returns></returns>
        [HttpPost("{clientId}")]
        public async Task<ActionResult<CallerIdPool>> Create(int clientId, CallerIdPool pool)
        {
            if (!_cs.ClientExists(clientId))
            {
                return NotFound();
            }
            if (pool.ClientId != clientId)
            {
                if (pool.ClientId == 0)
                {
                    pool.ClientId = clientId;
                }
                else
                {
                    return BadRequest();
                }
            }
            if (pool.PoolType == null)
            {
                return BadRequest();
            }
            if (string.IsNullOrEmpty(pool.PoolName))
            {
                return BadRequest();
            }

            var callerIdPool = await _nrs.PostCallerIdPool(pool);

            return Ok(new Response<CallerIdPool>(callerIdPool, "New CallerIdPool was Created Successfully."));
        }

        /// <summary>
        /// Gets the specified CallerId pool info
        /// </summary>
        /// <param name="poolId"></param>
        /// <returns></returns>
        [HttpGet("{poolId}")]
        public async Task<ActionResult<CallerIdPool>> Get(int poolId)
        {
            if (!await _nrs.NumberPoolNameExists(poolId))
            {
                return NotFound();
            }

            var callerIdPool = await _nrs.GetCallerIdPool(poolId);

            return Ok(new Response<CallerIdPool>(callerIdPool));
        }

        /// <summary>
        /// Allows you to change the name or type of a CallerID Pool
        /// </summary>
        /// <param name="poolId"></param>
        /// <param name="pool"></param>
        /// <returns></returns>
        [HttpPut("{poolId}")]
        public async Task<ActionResult<CallerIdPool>> Update(int poolId, CallerIdPool pool)
        {
            if (!await _nrs.NumberPoolNameExists(poolId))
            {
                return NotFound();
            }

            var callerIdPool = await _nrs.PutCallerIdPool(pool);

            return Ok(new Response<CallerIdPool>(callerIdPool, "CallerIdPool was Updated Successfully."));
        }

        /// <summary>
        /// Deletes a Callerid Pool and all traces of it in the system
        /// </summary>
        /// <param name="poolId"></param>
        /// <returns></returns>
        [HttpDelete("{poolId}")]
        public async Task<ActionResult> Delete(int poolId)
        {
            if (!await _nrs.NumberPoolNameExists(poolId))
            {
                return NotFound();
            }

            return await _nrs.DeleteCallerIdPool(poolId) ? NoContent() : BadRequest();
        }

        /// <summary>
        /// Gets CallerId Pool Types
        /// </summary>
        /// <returns></returns>
        [HttpGet("CallerIdPoolTypes")]
        public async Task<ActionResult<IEnumerable<PoolType>>> GetCallerIdPoolTypes()
        {
            IEnumerable<PoolType> poolTypes = await _nrs.GetCallerIdPoolTypes();
            return Ok(new Response<IEnumerable<PoolType>>(poolTypes));
        }
    }
}
