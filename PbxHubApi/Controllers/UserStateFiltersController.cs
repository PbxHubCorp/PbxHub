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
    /// Allows the user to manage the UserStates
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UserStateFiltersController : ControllerBase
    {
        private readonly IUserStateFiltersService _usfs;
        private readonly IClientService _cs;

        public UserStateFiltersController(
            IUserStateFiltersService usfs, IClientService cs)
        {
            _usfs = usfs;
            _cs = cs;
        }

        /// <summary>
        /// Create the UserState with Client ID
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="stateDto"></param>
        /// <returns></returns>
        [HttpPost("{clientId}")]
        public async Task<ActionResult<UserStateFilterDto>> Create(
            [FromRoute] int clientId, [FromBody] UserStateFilterDto stateDto)
        {
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound();
            }

            var state = await _usfs.CreateUserStateFilter(clientId, stateDto);

            return state != null ? Ok(new Response<UserStateFilterDto>(state, "New UserState was Created Successfully.")) : BadRequest();
        }

        /// <summary>
        /// Get the UserState by ID
        /// </summary>
        /// <param name="stateId"></param>
        /// <returns></returns>
        [HttpGet("{stateId}")]
        public async Task<ActionResult<UserStateFilterDto>> Get(
            [FromRoute] int stateId)
        {
            if (!await _usfs.UserStateFilterExistsById(stateId))
            {
                return NotFound();
            }

            var state = await _usfs.GetUserStateFilterById(stateId);
            return state != null ? Ok(new Response<UserStateFilterDto>(state)) : NotFound();
        }

        /// <summary>
        /// Update the UserState
        /// </summary>
        /// <param name="stateId"></param>
        /// <param name="stateDto"></param>
        /// <returns></returns>
        [HttpPut("{stateId}")]
        public async Task<ActionResult<UserStateFilterDto>> Update(
            [FromRoute] int stateId, [FromBody] UserStateFilterDto stateDto)
        {
            if (stateId != stateDto.StateId)
            {
                return BadRequest();
            }

            if (!await _usfs.UserStateFilterExistsById(stateId))
            {
                return NotFound();
            }

            var state = await _usfs.UpdateUserStateFilter(stateId, stateDto);

            return state != null ? Ok(new Response<UserStateFilterDto>(state, "UserState was Updated Successfully.")) : BadRequest();
        }

        /// <summary>
        /// Delete the UserState
        /// </summary>
        /// <param name="stateId"></param>
        /// <returns></returns>
        [HttpDelete("{stateId}")]
        public async Task<IActionResult> Delete(
            [FromRoute] int stateId)
        {
            if (!await _usfs.UserStateFilterExistsById(stateId))
            {
                return NotFound();
            }

            return await _usfs.DeleteUserStateFilter(stateId) ? NoContent() : BadRequest();
        }
    }
}
