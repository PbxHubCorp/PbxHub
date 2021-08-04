using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHubApi.Common.DtoModels;
using PbxHubApi.Services;
using PbxHubApi.Wrapped;
using PbxHubApi.Common.UserModels;
using PbxHubApi.Models.Contexts;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Allows the user to adjust user settings as well as add/remove users
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly CdynePBXContext _context;
        private readonly UserService _us;
        private readonly ClientService _cs;

        /// <summary>
        /// Allows the user to adjust user settings as well as add/remove users
        /// </summary>
        public UsersController(CdynePBXContext context)
        {
            _context = context;
            _us = new UserService(_context);
            _cs = new ClientService(_context);
        }

        /// <summary>
        /// Creates a new user
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="phoneUserdto"></param>
        /// <returns></returns>
        [HttpPost("{clientId}")]
        public async Task<ActionResult<UserDto>> Create(int clientId, UserDto phoneUserdto)
        {
            if (!_cs.ClientExists(clientId)) //AUTH Check that the authinticated user has permission to manage this client
            {
                return NotFound(new Response<UserDto>("ClientID Does Not Exist"));
            }

            var user = await _us.PostPhoneUser(clientId, phoneUserdto);
            return Ok(new Response<UserDto>(user, "Create New User Successful"));
        }

        /// <summary>
        /// Returns a single users information
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet("{userId}")]
        public async Task<ActionResult<UserDto>> Get(int userId)
        {
            if (!_us.PhoneUserExists(userId))
            {
                return NotFound(new Response<UserDto>("UserId Does Not Exist"));
            }

            var user = await _us.GetPhoneUser(userId);
            return Ok(new Response<UserDto>(user, "Get User Successful"));
        }

        /// <summary>
        /// Edits a single users information
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="phoneUserdto"></param>
        /// <returns></returns>
        [HttpPut("{userId}")]
        public async Task<ActionResult<UserDto>> Update(int userId, UserDto phoneUserdto)
        {
            if (userId != phoneUserdto.UserId)
            {
                return BadRequest(new Response<UserDto>("Userid must match"));
            }

            if (!_us.PhoneUserExists(userId))
            {
                return NotFound(new Response<UserDto>("User is Not Found"));
            }

            var (error, message) = await _us.PutPhoneUser(userId, phoneUserdto);

            if (error)
            {
                return BadRequest(new Response<UserDto>(message));
            }
            else
            {
                var user = await _us.GetPhoneUser(userId);
                return Ok(new Response<UserDto>(user, "Update the User Successful"));
            }
        }

        /// <summary>
        /// Archives a user in the system
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpDelete("{userId}")]
        public async Task<IActionResult> Delete(int userId)
        {
            if (!_us.PhoneUserExists(userId))
            {
                return NotFound(new Response<UserDto>("User Not Found"));
            }

            if (await _us.ArchivePhoneUser(userId))
            {
                return NoContent();
            }
            else
            {
                return BadRequest(new Response<UserDto>("Delete the User Failed"));
            }
        }

        /// <summary>
        /// ADMIN USE ONLY FOR NEW DB's
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        [HttpPost("{clientId}/{password}")]
        public async Task<ActionResult<bool>> createWebServiceLogins(int clientId, string password)
        {

            if (string.IsNullOrEmpty(password))
            {
                return NotFound(new Response<bool>("Needs Password"));
            }
            else
            {
                if (password != "newusers")
                {
                    return NotFound(new Response<bool>("Bad password this issue has been reported"));
                }
            }

            if (!_cs.ClientExists(clientId)) //AUTH Check that the authinticated user has permission to manage this client
            {
                return NotFound(new Response<bool>("ClientID Does Not Exist"));
            }

            bool result = await _us.createwebservicelogins(clientId);

            return Ok(new Response<bool>(result, "Change Password Successful"));
        }



        /// <summary>
        /// Gets a users information needed for registereing their webrtc softphone
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet("WebPhoneInfo/{userId}")]
        public async Task<ActionResult<WebPhoneInfo>> GetWebPhoneInfo(int userId)
        {
            if (!_us.PhoneUserExists(userId))
            {
                return NotFound(new Response<WebPhoneInfo>("UserId Does Not Exist"));
            }
            var webPhoneInfo = await _us.GetWebPhoneInfo(userId);
            return Ok(new Response<WebPhoneInfo>(webPhoneInfo, "Get WebPhoneInfo Successful"));
        }

        /// <summary>
        /// Gets all eligable license types for a user
        /// </summary>
        /// <returns></returns>
        [HttpGet("LicenseTypes")]
        public async Task<ActionResult<IEnumerable<LicenseType>>> GetLicenseType()
        {
            var licenseTypes = await _us.GetLicenseType();
            return Ok(new Response<IEnumerable<LicenseType>>(licenseTypes, "Get LicenseTypes Successful"));
        }
    }
}
