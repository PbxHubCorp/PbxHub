using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Common.QueueModels;
using PbxHubApi.Common.SharedModels;
using PbxHubApi.Common.UserModels;
using PbxHubApi.Filters;
using PbxHubApi.Helpers;
using PbxHubApi.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Allows the user to adjust user settings as well as add/remove users
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _us;
        private readonly IClientService _cs;
        private readonly IUriService _uris;

        /// <summary>
        /// Allows the user to adjust user settings as well as add/remove users
        /// </summary>
        public UsersController(
            IUserService us, IClientService cs, IUriService uris)
        {
            _us = us;
            _cs = cs;
            _uris = uris;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserLite>>> GetList(
            [FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _us.GetUsers(validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<UserLite>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        /// <summary>
        /// Creates a new user
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="phoneUserDto"></param>
        /// <returns></returns>
        [HttpPost("{clientId}")]
        public async Task<ActionResult<UserDto>> Create(
            [FromRoute] int clientId, [FromBody] UserDto phoneUserDto)
        {
            if (!await _cs.ClientExistsById(clientId)) //AUTH Check that the authinticated user has permission to manage this client
            {
                return NotFound();
            }

            var user = await _us.CreatePhoneUser(clientId, phoneUserDto);
            return user != null ? Ok(new Response<UserDto>(user, "New User was Created Successfully.")) : BadRequest();
        }

        /// <summary>
        /// Returns a single users information
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet("{userId}")]
        public async Task<ActionResult<UserDto>> Get(
            [FromRoute] int userId)
        {
            if (!await _us.PhoneUserExistsById(userId))
            {
                return NotFound();
            }

            var user = await _us.GetPhoneUserById(userId);
            return user != null ? Ok(new Response<UserDto>(user)) : NotFound();
        }

        /// <summary>
        /// Edits a single users information
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="phoneUserDto"></param>
        /// <returns></returns>
        [HttpPut("{userId}")]
        public async Task<ActionResult<UserDto>> Update(
            [FromRoute] int userId, [FromBody] UserDto phoneUserDto)
        {
            if (userId != phoneUserDto.UserId)
            {
                return BadRequest();
            }

            if (!await _us.PhoneUserExistsById(userId))
            {
                return NotFound();
            }

            var user = await _us.UpdatePhoneUser(userId, phoneUserDto);
            return user != null ? Ok(new Response<UserDto>(user, "User was Updated Successfully.")) : BadRequest();
        }

        /// <summary>
        /// Archives a user in the system
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpDelete("{userId}")]
        public async Task<IActionResult> Delete(
            [FromRoute] int userId)
        {
            if (!await _us.PhoneUserExistsById(userId))
            {
                return NotFound();
            }

            return await _us.ArchivePhoneUser(userId) ? NoContent() : BadRequest();
        }

        /// <summary>
        /// ADMIN USE ONLY FOR NEW DB's
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        [HttpPost("{clientId}/{password}")]
        public async Task<ActionResult<bool>> CreateWebServiceLogins(
            [FromRoute] int clientId, [FromRoute] string password)
        {

            if (string.IsNullOrEmpty(password))
            {
                return NotFound();
            }
            else
            {
                if (password != "newusers")
                {
                    return BadRequest();
                }
            }

            if (!await _cs.ClientExistsById(clientId)) //AUTH Check that the authinticated user has permission to manage this client
            {
                return NotFound();
            }

            bool result = await _us.CreateWebServiceLogins(clientId);
            return result == true ? Ok(new Response<bool>(result, "Password was Changed Successfully")) : BadRequest();
        }

        /// <summary>
        /// Gets a users information needed for registereing their webrtc softphone
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet("WebPhoneInfo/{userId}")]
        public async Task<ActionResult<WebPhoneInfo>> GetWebPhoneInfo(
            [FromRoute] int userId)
        {
            if (!await _us.PhoneUserExistsById(userId))
            {
                return NotFound();
            }

            var webPhoneInfo = await _us.GetWebPhoneInfo(userId);
            return webPhoneInfo != null ? Ok(new Response<WebPhoneInfo>(webPhoneInfo)) : BadRequest();
        }

        /// <summary>
        /// Gets all eligable license types for a user
        /// </summary>
        /// <returns></returns>
        [HttpGet("LicenseTypes")]
        public async Task<ActionResult<IEnumerable<LicenseType>>> GetLicenseTypes()
        {
            var licenseTypes = await _us.GetLicenseTypes();
            return Ok(new Response<IEnumerable<LicenseType>>(licenseTypes));
        }

        /// <summary>
        /// Gets Queues that the user is in
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="pageFilter"></param>
        /// <param name="searchFilter"></param>
        /// <returns></returns>
        [HttpGet("Queues/{userId}")]
        public async Task<ActionResult<IEnumerable<QueueDto>>> GetQueues(
            [FromRoute] int userId, [FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _us.GetQueues(userId, validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<QueueDto>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        /// <summary>
        /// Returns a list of the destination types allowed for call forwarding
        /// </summary>
        /// <returns>OK(Response)</returns>
        [HttpGet("/CallForwardDestinationTypes")]
        public async Task<ActionResult<List<DestinationType>>> GetCallForwardDestinationTypes() =>
            Ok(new Response<List<DestinationType>>(await _us.GetCallForwardDestinationTypes()));

    }
}
