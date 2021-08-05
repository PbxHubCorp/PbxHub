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
                return NotFound();
            }

            var user = await _us.PostPhoneUser(clientId, phoneUserdto);

            return Ok(new Response<UserDto>(user, "New User was Created Successfully."));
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
                return NotFound();
            }

            var user = await _us.GetPhoneUser(userId);

            return Ok(new Response<UserDto>(user));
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
                return BadRequest();
            }

            if (!_us.PhoneUserExists(userId))
            {
                return NotFound();
            }

            var (error, message) = await _us.PutPhoneUser(userId, phoneUserdto);

            if (error)
            {
                return BadRequest();
            }
            else
            {
                var user = await _us.GetPhoneUser(userId);
                return Ok(new Response<UserDto>(user, "User was Updated Successfully."));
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
        public async Task<ActionResult<bool>> CreateWebServiceLogins(int clientId, string password)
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

            if (!_cs.ClientExists(clientId)) //AUTH Check that the authinticated user has permission to manage this client
            {
                return NotFound();
            }

            bool result = await _us.createwebservicelogins(clientId);

            return Ok(new Response<bool>(result, "Password was Changed Successfully"));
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
                return NotFound();
            }

            var webPhoneInfo = await _us.GetWebPhoneInfo(userId);

            return Ok(new Response<WebPhoneInfo>(webPhoneInfo));
        }

        /// <summary>
        /// Gets all eligable license types for a user
        /// </summary>
        /// <returns></returns>
        [HttpGet("LicenseTypes")]
        public async Task<ActionResult<IEnumerable<LicenseType>>> GetLicenseType()
        {
            var licenseTypes = await _us.GetLicenseType();
            return Ok(new Response<IEnumerable<LicenseType>>(licenseTypes));
        }
    }
}
