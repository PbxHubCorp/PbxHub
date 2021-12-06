using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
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

        [HttpGet("{stateId}")]
        public async Task<ActionResult<UserStateFilterDto>> Get(
            [FromRoute] int stateId)
        {
            var state = await _usfs.GetUserStateFilterById(stateId);
            return state != null ? Ok(new Response<UserStateFilterDto>(state)) : NotFound();
        }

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
