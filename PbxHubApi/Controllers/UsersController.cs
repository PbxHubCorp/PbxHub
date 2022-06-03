using Microsoft.AspNetCore.Mvc;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Common.QueueModels;
using PbxHubApi.Common.SharedModels;
using PbxHubApi.Common.UserModels;
using PbxHubApi.Filters;
using PbxHubApi.Helpers;
using PbxHubApi.Services;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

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
        private readonly IPbxControlService _pcs;

        /// <summary>
        /// Allows the user to adjust user settings as well as add/remove users
        /// </summary>
        public UsersController(
            IUserService us, IClientService cs, IUriService uris, IPbxControlService pcs)
        {
            _us = us;
            _cs = cs;
            _uris = uris;
            _pcs = pcs;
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
                return NotFound(Response<UserDto>.Failed("Unable to find the Client."));
            }

            var user = await _us.CreatePhoneUser(clientId, phoneUserDto);
            return user != null 
                ? Ok(new Response<UserDto>(user, "New User was Created Successfully.")) 
                : BadRequest(Response<UserDto>.Failed("An error occurred on the server. Unable to create the User."));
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
                return NotFound(Response<UserDto>.Failed("Unable to find the User."));
            }

            var user = await _us.GetPhoneUserById(userId);
            return user != null 
                ? Ok(new Response<UserDto>(user)) 
                : BadRequest(Response<UserDto>.Failed("An error occurred on the server. Unable to get the User."));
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
                return BadRequest(Response<UserDto>.Failed("The user's Id is not matching."));
            }

            if (!await _us.PhoneUserExistsById(userId))
            {
                return NotFound(Response<UserDto>.Failed("Unable to find the User."));
            }

            var user = await _us.UpdatePhoneUser(userId, phoneUserDto);
            return user != null 
                ? Ok(new Response<UserDto>(user, "User was Updated Successfully.")) 
                : BadRequest(Response<UserDto>.Failed("An error occurred on the server. Unable to update the User."));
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
                return NotFound(Response<bool>.Failed(false, "Unable to find the User."));
            }

            return await _us.ArchivePhoneUser(userId) 
                ? NoContent() 
                : BadRequest(Response<bool>.Failed(false, "An error occurred on the server. Unable to delete the User."));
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
                return BadRequest(Response<bool>.Failed(false, "The password is invalid."));
            }
            else
            {
                if (password != "newusers")
                {
                    return BadRequest(Response<bool>.Failed(false, "The password is invalid."));
                }
            }

            if (!await _cs.ClientExistsById(clientId)) //AUTH Check that the authinticated user has permission to manage this client
            {
                return NotFound(Response<bool>.Failed(false, "Unable to find the Client."));
            }

            bool result = await _us.CreateWebServiceLogins(clientId);
            return result == true 
                ? Ok(new Response<bool>(result, "Password was Changed Successfully")) 
                : BadRequest(Response<bool>.Failed(false, "An error occurred on the server. Unable to change the password."));
        }

        /// <summary>
        /// Gets a users information needed for registering their webrtc softphone
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet("WebPhoneInfo/{userId}")]
        public async Task<ActionResult<WebPhoneInfo>> GetWebPhoneInfo(
            [FromRoute] int userId)
        {
            if (!await _us.PhoneUserExistsById(userId))
            {
                return NotFound(Response<WebPhoneInfo>.Failed("Unable to find the User."));
            }

            var webPhoneInfo = await _us.GetWebPhoneInfoById(userId);
            return webPhoneInfo != null 
                ? Ok(new Response<WebPhoneInfo>(webPhoneInfo)) 
                : BadRequest(Response<WebPhoneInfo>.Failed("An error occurred on the server. Unable to get the phone information."));
        }

        /// <summary>
        /// Gets a users information needed for registering their webrtc softphone
        /// </summary>
        /// <param name="userKey"></param>
        /// <returns></returns>
        [HttpGet("WebPhoneInfoByKey/{userKey}")]
        public async Task<ActionResult<WebPhoneInfo>> GetWebPhoneInfoByKey(
            [FromRoute] Guid userKey)
        {
            if (!await _us.PhoneUserExistsByKey(userKey))
            {
                return NotFound(Response<WebPhoneInfo>.Failed("Unable to find the User."));
            }

            var webPhoneInfo = await _us.GetWebPhoneInfoByKey(userKey);
            return webPhoneInfo != null 
                ? Ok(new Response<WebPhoneInfo>(webPhoneInfo)) 
                : BadRequest(Response<WebPhoneInfo>.Failed("An error occurred on the server. Unable to get the phone information."));
        }

        /// <summary>
        /// Gets all eligible license types for a user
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
            if (!await _us.PhoneUserExistsById(userId))
            {
                return NotFound(Response<IEnumerable<QueueDto>>.Failed("Unable to find the User."));
            }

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
        [HttpGet("CallForwardDestinationTypes")]
        public async Task<ActionResult<List<DestinationType>>> GetCallForwardDestinationTypes() =>
            Ok(new Response<List<DestinationType>>(await _us.GetCallForwardDestinationTypes()));

        /// <summary>
        /// Pauses call recording for the channel
        /// </summary>
        /// <param name="channelKey"></param>
        /// <returns></returns>
        [HttpPost("PauseMonitor/{channelKey}")]
        public async Task<ActionResult<bool>> PauseChannelMonitor(
            [FromRoute] Guid channelKey)
        {
            var pbxIp = await _pcs.GetPbxIpByChannelKey(channelKey);
            if (Equals(pbxIp, IPAddress.None))
            {
                return NotFound(Response<bool>.Failed("Unable to fine the Channel."));
            }

            return Ok(await _us.PauseChannelMonitor(pbxIp, channelKey));
        }

        /// <summary>
        /// Resumes call recording for the channel
        /// </summary>
        /// <param name="channelKey"></param>
        /// <returns></returns>
        [HttpPost("ResumeMonitor/{channelKey}")]
        public async Task<ActionResult<bool>> ResumeChannelMonitor(
            [FromRoute] Guid channelKey)
        {
            var pbxIp = await _pcs.GetPbxIpByChannelKey(channelKey);
            if (Equals(pbxIp, IPAddress.None))
            {
                return NotFound(Response<bool>.Failed("Unable to find the Channel."));
            }
            
            return Ok(await _us.ResumeChannelMonitor(pbxIp, channelKey));
        }

        /// <summary>
        /// Allows the User to manually end their wrap timer and return to idle
        /// Note: If the user has DND enabled then this method will set them to DND instead of idle.
        /// Only works if the user is actively registered to a PBX.
        /// </summary>
        /// <param name="userKey"></param>
        /// <param name="reason"></param>
        /// <returns></returns>
        [HttpPost("EndWrap/{userKey}/{reason}")]
        public async Task<ActionResult<bool>> ManualEndWrap(
            [FromRoute] Guid userKey, [FromRoute] string reason)
        {
            var pbxIp = await _pcs.GetPbxIpByUserKey(userKey);
            if (Equals(pbxIp, IPAddress.None))
            {
                return NotFound(new Response<bool>(false, "PbxIp Not Found. User May Be Offline"));
            }

            return Ok(await _us.ManualEndWrap(pbxIp, userKey, reason));
        }

        /// <summary>
        /// Toggles Follow Me for the user if there are Follow Me Dial Strings otherwise only disables Follow Me
        /// </summary>
        /// <param name="userKey"></param>
        /// <returns></returns>
        [HttpPost("FollowMeToggle/{userKey}")]
        public async Task<ActionResult<bool>> FollowMeToggle([FromRoute] Guid userKey)
        {
            var pbxIp = await _pcs.GetPbxIpByUserKey(userKey);
            if (Equals(pbxIp, IPAddress.None))
            {
                return BadRequest(Response<bool>.Failed("PbxIp Not Found. User may be offline"));
            }
            
            return Ok(await _us.FollowMeToggle(userKey));
        }

        /// <summary>
        /// Initiates a normal call to the dial string and an auto answer call to the user
        /// </summary>
        /// <param name="autoAnswerDial"></param>
        /// <returns>ChannelID or Guid.Empty</returns>
        [HttpPost("AutoAnswerDial/{userKey}")]
        public async Task<ActionResult<Guid>> AutoAnswerDial(AutoAnswerDial autoAnswerDial)
        {
            var pbxIp = await _pcs.GetPbxIpByUserKey(autoAnswerDial.UserKey);
            if (Equals(pbxIp, IPAddress.None))
            {
                return NotFound(Response<Guid>.Failed("PbxIp Not Found. User may be offline"));
            }
            
            return Ok(await _us.ApiDialPhone(pbxIp, autoAnswerDial));
        }

        /// <summary>
        /// End a call for the specified channel
        /// </summary>
        /// <param name="channelKey">The ChannelKey of the call you want to end</param>
        /// <returns></returns>
        [HttpPost("CloseChannel/{channelKey}")]
        public async Task<ActionResult<bool>> CloseChannel([FromRoute] Guid channelKey)
        {
            var pbxIp = await _pcs.GetPbxIpByChannelKey(channelKey);
            if (Equals(pbxIp, IPAddress.None))
            {
                return NotFound(Response<bool>.Failed("Unable to Find Active Channel"));
            }
            
            return Ok(await _us.ApiEndCall(pbxIp, channelKey));
        }

        /// <summary>
        /// Toggles DND state for the user
        /// </summary>
        /// <param name="userKey"></param>
        /// <returns>
        /// User Not Found,
        /// No active registration for this peer,
        /// DND Enabled,
        /// DND Disabled,
        /// DND Not Allowed
        /// </returns>
        [HttpPost("ToggleDnd/{userKey}")]
        public async Task<ActionResult<string>> ToggleDnd([FromRoute] Guid userKey)
        {
            var pbxIp = await _pcs.GetPbxIpByUserKey(userKey);
            if (Equals(pbxIp, IPAddress.None))
            {
                return NotFound(Response<bool>.Failed("PbxIp Not Found. User may be offline"));
            }
            
            return Ok(await _us.ToggleDnd(pbxIp, userKey));
        }

        /// <summary>
        /// Returns a list of users
        /// </summary>
        /// /// <param name="userKey"></param>
        /// <returns></returns>
        [HttpGet("GetDirectory")]
        public async Task<ActionResult<List<DirectoryUser>>> GetDirectory(Guid userKey) =>
            Ok(await _us.GetDirectory(userKey));

        /// <summary>
        /// If you pass in a matching user key and extension then this will get the State of that user.
        /// if you pass in a User Key and someone else's extension, then it will return the Directory User info for that extension number
        /// </summary>
        /// <param name="userKey"></param>
        /// <param name="extension"></param>
        /// <returns></returns>
        [HttpGet("GetUserState")]
        public async Task<ActionResult<DirectoryUser>> GetUserState(Guid userKey, int extension) =>
            Ok(await _us.GetUserState(userKey, extension));        
    }
}
