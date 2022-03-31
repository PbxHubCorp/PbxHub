using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Wrappers;
using PbxHubApi.Services;
using PbxHubApi.Services.Reporting;
using PbxHubApi.Common.ReportingModels;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Allows the user to manage the CallStates
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CallStateFiltersController : ControllerBase
    {
        private readonly ICallStateFiltersService _csfs;
        private readonly IClientService _cs;

        public CallStateFiltersController(
            ICallStateFiltersService csfs, IClientService cs)
        {
            _csfs = csfs;
            _cs = cs;
        }

        /// <summary>
        /// Create the new CallState
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="stateDto"></param>
        /// <returns></returns>
        [HttpPost("{clientId}")]
        public async Task<ActionResult<CallStateFilterDto>> Create(
            [FromRoute] int clientId, [FromBody] CallStateFilterDto stateDto)
        {
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound();
            }

            var state = await _csfs.CreateCallStateFilter(clientId, stateDto);

            return state != null ? Ok(new Response<CallStateFilterDto>(state, "New CallState was Created Successfully.")) : BadRequest();
        }

        /// <summary>
        /// Get the CallState with Id
        /// </summary>
        /// <param name="stateId"></param>
        /// <returns></returns>
        [HttpGet("{stateId}")]
        public async Task<ActionResult<CallStateFilterDto>> Get(
            [FromRoute] int stateId)
        {
            if (!await _csfs.CallStateFilterExistsById(stateId))
            {
                return NotFound();
            }

            var state = await _csfs.GetCallStateFilterById(stateId);
            return state != null ? Ok(new Response<CallStateFilterDto>(state)) : NotFound();
        }

        /// <summary>
        /// Update the CallState
        /// </summary>
        /// <param name="stateId"></param>
        /// <param name="stateDto"></param>
        /// <returns></returns>
        [HttpPut("{stateId}")]
        public async Task<ActionResult<CallStateFilterDto>> Update(
            [FromRoute] int stateId, [FromBody] CallStateFilterDto stateDto)
        {
            if (stateId != stateDto.StateId)
            {
                return BadRequest();
            }

            if (!await _csfs.CallStateFilterExistsById(stateId))
            {
                return NotFound();
            }

            var state = await _csfs.UpdateCallStateFilter(stateId, stateDto);

            return state != null ? Ok(new Response<CallStateFilterDto>(state, "CallState was Updated Successfully.")) : BadRequest();
        }

        /// <summary>
        /// Delete the CallState by ID
        /// </summary>
        /// <param name="stateId"></param>
        /// <returns></returns>
        [HttpDelete("{stateId}")]
        public async Task<IActionResult> Delete(
            [FromRoute] int stateId)
        {
            if (!await _csfs.CallStateFilterExistsById(stateId))
            {
                return NotFound();
            }

            return await _csfs.DeleteCallStateFilter(stateId) ? NoContent() : BadRequest();
        }
    }
}
