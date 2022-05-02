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
                return NotFound();
            }

            var webPhoneInfo = await _us.GetWebPhoneInfoById(userId);
            return webPhoneInfo != null ? Ok(new Response<WebPhoneInfo>(webPhoneInfo)) : BadRequest();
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
                return NotFound();
            }

            var webPhoneInfo = await _us.GetWebPhoneInfoByKey(userKey);
            return webPhoneInfo != null ? Ok(new Response<WebPhoneInfo>(webPhoneInfo)) : BadRequest();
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
            var pbxip = await _pcs.GetPbxIpByChannelKey(channelKey);
            if (pbxip == IPAddress.None)
            {
                return BadRequest(new Response<bool>(false, "Channel Not Found"));
            }

            var ret = await _us.PauseChannelMonitor(pbxip, channelKey);

            return ret ? Ok(new Response<bool>(ret, "Channel Monitor Paused")) :
                BadRequest(new Response<bool>(ret, "Channel Monitor Not Paused"));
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
            var pbxip = await _pcs.GetPbxIpByChannelKey(channelKey);
            if (pbxip == IPAddress.None)
            {
                return BadRequest(new Response<bool>(false, "Channel Not Found"));
            }

            var ret = await _us.ResumeChannelMonitor(pbxip, channelKey);

            return ret ? Ok(new Response<bool>(ret, "Channel Monitor Resumed")) :
                BadRequest(new Response<bool>(ret, "Channel Monitor Not Resumed"));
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
            var pbxip = await _pcs.GetPbxIpByUserKey(userKey);
            if (pbxip == IPAddress.None)
            {
                return BadRequest(new Response<bool>(false, "PbxIp Not Found. User may be offline"));
            }

            var ret = await _us.ManualEndWrap(pbxip, userKey, reason);

            return ret ? Ok(new Response<bool>(ret, "Wrap Timer Ended")) :
                BadRequest(new Response<bool>(ret, "Wrap Timer Not Ended"));

        }

        /// <summary>
        /// Toggles Follow Me for the user if there are Follow Me Dial Strings otherwise only disables Follow Me
        /// </summary>
        /// <param name="userKey"></param>
        /// <returns></returns>
        [HttpPost("FollowMeToggle/{userKey}")]
        public async Task<ActionResult<bool>> FollowMeToggle([FromRoute] Guid userKey)
        {
            var pbxip = await _pcs.GetPbxIpByUserKey(userKey);
            if (pbxip == IPAddress.None)
            {
                return BadRequest(new Response<bool>(false, "PbxIp Not Found. User may be offline"));
            }

            var ret = await _us.FollowMeToggle(userKey);

            return ret ? Ok(new Response<bool>(ret, "Follow Me Enabled")) :
                Ok(new Response<bool>(ret, "Follow Me Disaled"));
        }

        /// <summary>
        /// Initiates a normal call to the dial string and an auto answer call to the user
        /// </summary>
        /// <param name="autoAnswerDial"></param>
        /// <returns>ChannelID or Guid.Empty</returns>
        [HttpPost("AutoAnswerDial/{userKey}")]
        public async Task<ActionResult<Guid>> AutoAnswerDial(AutoAnswerDial autoAnswerDial)
        {
            var pbxip = await _pcs.GetPbxIpByUserKey(autoAnswerDial.UserKey);
            if (pbxip == IPAddress.None)
            {
                return BadRequest(new Response<Guid>(Guid.Empty, "PbxIp Not Found"));
            }

            var ret = await _us.ApiDialPhone(pbxip, autoAnswerDial);

            return ret != Guid.Empty ? Ok(new Response<Guid>(ret, "Call Initiated")) :
                BadRequest(new Response<Guid>(ret, "Call not Initiated User May be Offline"));
        }

        /// <summary>
        /// End a call for the specified channel
        /// </summary>
        /// <param name="channelKey">The ChannelKey of the call you want to end</param>
        /// <returns></returns>
        [HttpPost("CloseChannel/{channelKey}")]
        public async Task<ActionResult<bool>> CloseChannel([FromRoute] Guid channelKey)
        {
            var pbxip = await _pcs.GetPbxIpByChannelKey(channelKey);
            if (pbxip == IPAddress.None)
            {
                return BadRequest(new Response<bool>(false, "Unable to Find Active Channel"));
            }

            var ret = await _us.ApiEndCall(pbxip, channelKey);

            return ret ? Ok(new Response<bool>(ret, "Channel Close Called")) :
                BadRequest(new Response<bool>(ret, "Channel Not Closed"));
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
            var pbxip = await _pcs.GetPbxIpByUserKey(userKey);
            if (pbxip == IPAddress.None)
            {
                return BadRequest(new Response<string>(null, "User Not Found"));
            }

            var ret = await _us.ToggleDnd(pbxip, userKey);

            return string.IsNullOrEmpty(ret) ? Ok(new Response<string>(ret)) :
                BadRequest(new Response<string>(ret, "UnspecifiedError"));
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
