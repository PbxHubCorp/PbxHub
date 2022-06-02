using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using System.Collections.Generic;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Services;
using PbxHubApi.Common.NumberRouteModels;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Enables the user to create change and delete CallerIdPool for their system
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CallerIdPoolsController : ControllerBase
    {
        private readonly ICallerIdPoolService _cips;
        private readonly IClientService _cs;

        /// <summary>
        /// Allows the user to route inbound calls based on the callerid and phone number dialed. As well as created outbound callerid pools to be used by dialplans or users.
        /// </summary>
        public CallerIdPoolsController(
            ICallerIdPoolService cips, IClientService cs)
        {
            _cips = cips;
            _cs = cs;
        }

        /// <summary>
        /// Creates a new CallerID Pool to be used by outbound routes or users
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="pool"></param>
        /// <returns></returns>
        [HttpPost("{clientId}")]
        public async Task<ActionResult<CallerIdPool>> Create(
            [FromRoute] int clientId, [FromBody] CallerIdPool pool)
        {
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the client"));
            }

            if (pool.ClientId != clientId)
            {
                if (pool.ClientId == 0)
                {
                    pool.ClientId = clientId;
                }
                else
                {
                    return BadRequest(PbxHub.Shared.Wrappers.Response.Failed("The client is not match."));
                }
            }

            if (pool.PoolType == null)
            {
                return BadRequest(PbxHub.Shared.Wrappers.Response.Failed("PoolType cannot be null."));
            }

            if (string.IsNullOrEmpty(pool.PoolName))
            {
                return BadRequest(PbxHub.Shared.Wrappers.Response.Failed("Pool's name is not set."));
            }

            var callerIdPool = await _cips.CreateCallerIdPool(pool);

            return callerIdPool != null 
                ? Ok(new Response<CallerIdPool>(callerIdPool, "New CallerIdPool was Created Successfully.")) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to create the CallerIdPool."));
        }

        /// <summary>
        /// Gets the specified CallerId pool info
        /// </summary>
        /// <param name="poolId"></param>
        /// <returns></returns>
        [HttpGet("{poolId}")]
        public async Task<ActionResult<CallerIdPool>> Get(
            [FromRoute] int poolId)
        {
            if (!await _cips.CallerIdPoolExistsById(poolId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the CallerIdPool."));
            }

            var callerIdPool = await _cips.GetCallerIdPoolById(poolId);
            return callerIdPool != null 
                ? Ok(new Response<CallerIdPool>(callerIdPool)) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to get the CallerIdPool."));
        }

        /// <summary>
        /// Allows you to change the name or type of a CallerID Pool
        /// </summary>
        /// <param name="poolId"></param>
        /// <param name="pool"></param>
        /// <returns></returns>
        [HttpPut("{poolId}")]
        public async Task<ActionResult<CallerIdPool>> Update(
            [FromRoute] int poolId, [FromBody] CallerIdPool pool)
        {
            if (!await _cips.CallerIdPoolExistsById(poolId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the CallerIdPool."));
            }

            var callerIdPool = await _cips.UpdateCallerIdPool(poolId, pool);

            return callerIdPool != null 
                ? Ok(new Response<CallerIdPool>(callerIdPool, "CallerIdPool was Updated Successfully.")) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to update the CallerIdPool."));
        }

        /// <summary>
        /// Deletes a Callerid Pool and all traces of it in the system
        /// </summary>
        /// <param name="poolId"></param>
        /// <returns></returns>
        [HttpDelete("{poolId}")]
        public async Task<ActionResult> Delete(
            [FromRoute] int poolId)
        {
            if (!await _cips.CallerIdPoolExistsById(poolId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the CallerIdPool."));
            }

            return await _cips.DeleteCallerIdPool(poolId) 
                ? NoContent() 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to delete the CallerIdPool."));
        }

        /// <summary>
        /// Gets CallerId Pool Types
        /// </summary>
        /// <returns></returns>
        [HttpGet("CallerIdPoolTypes")]
        public async Task<ActionResult<IEnumerable<PoolType>>> GetCallerIdPoolTypes()
        {
            IEnumerable<PoolType> poolTypes = await _cips.GetCallerIdPoolTypes();
            return Ok(new Response<IEnumerable<PoolType>>(poolTypes));
        }
    }
}
