using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PbxHubApi.Common.Databases.Microsoft.Pbx.Data;
using PbxHubApi.Common.Dto;
using PbxHubApi.Common.Services;
using PbxHubApi.Common.UserModels;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Allows the user to adjust user settings as well as add/remove users
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly CdynePBXContext _context;
        private readonly UserService _us;
        private readonly ClientService _cs;

        /// <summary>
        /// Allows the user to adjust user settings as well as add/remove users
        /// </summary>
        public UserController(CdynePBXContext context)
        {
            _context = context;
            _us = new UserService(_context);
            _cs = new ClientService(_context);
        }

        /// <summary>
        /// Returns a single users information
        /// </summary>
        /// <param name="userid"></param>
        /// <returns></returns>
        [HttpGet("{userid}")]
        public async Task<ActionResult<UserDto>> GetPhoneUser(int userid)
        {
            if (!_us.PhoneUserExists(userid))
            {
                return NotFound("UserId Does Not Exist");
            }

            return await _us.GetPhoneUser(userid);
        }

        /// <summary>
        /// Edits a single users information
        /// </summary>
        /// <param name="userid"></param>
        /// <param name="phoneUserdto"></param>
        /// <returns></returns>
        [HttpPut("{userid}")]
        public async Task<IActionResult> PutPhoneUser(int userid, UserDto phoneUserdto)
        {
            if (userid != phoneUserdto.UserId)
            {
                return BadRequest("userid must match");
            }

            if (!_us.PhoneUserExists(userid))
            {
                return NotFound("UserId Does Not Exist");
            }

            var (error, message) = await _us.PutPhoneUser(userid, phoneUserdto);

            if (error)
            {
                return BadRequest(message);
            }
            else
            {
                return NoContent();
            }
        }

        /// <summary>
        /// Creates a new user
        /// </summary>
        /// <param name="clientid"></param>
        /// <param name="phoneUserdto"></param>
        /// <returns></returns>
        [HttpPost("{clientid}")]
        public async Task<ActionResult<UserDto>> PostPhoneUser(int clientid, UserDto phoneUserdto)
        {
            if (!_cs.ClientExists(clientid)) //AUTH Check that the authinticated user has permission to manage this client
            {
                return NotFound("ClientID Does Not Exist");
            }

            return await _us.PostPhoneUser(clientid, phoneUserdto);
        }

        /// <summary>
        /// ADMIN USE ONLY FOR NEW DB's
        /// </summary>
        /// <param name="clientid"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        [HttpPost("{clientid}/{password}")]
        public async Task<ActionResult<bool>> createwebservicelogins(int clientid, string password)
        {

            if (string.IsNullOrEmpty(password))
            {
                return NotFound("needs password");
            }
            else
            {
                if (password != "newusers")
                {
                    return NotFound("bad password this issue has been reported");
                }
            }

            if (!_cs.ClientExists(clientid)) //AUTH Check that the authinticated user has permission to manage this client
            {
                return NotFound("ClientID Does Not Exist");
            }

            return await _us.createwebservicelogins(clientid);
        }

        /// <summary>
        /// Archives a user in the system
        /// </summary>
        /// <param name="userid"></param>
        /// <returns></returns>
        [HttpDelete("{userid}")]
        public async Task<IActionResult> ArchivePhoneUser(int userid)
        {
            if (!_us.PhoneUserExists(userid))
            {
                return NotFound("User Not Found");
            }

            if (await _us.ArchivePhoneUser(userid))
            {
                return NoContent();
            }
            else
            {
                return BadRequest();
            }
        }

        /// <summary>
        /// Gets a users information needed for registereing their webrtc softphone
        /// </summary>
        /// <param name="userid"></param>
        /// <returns></returns>
        [HttpGet("GetWebPhoneInfo/{userid}")]
        public async Task<ActionResult<WebPhoneInfo>> GetWebPhoneInfo(int userid)
        {
            if (!_us.PhoneUserExists(userid))
            {
                return NotFound("UserId Does Not Exist");
            }
            return await _us.GetWebPhoneInfo(userid);
        }

        /// <summary>
        /// Gets all eligable license types for a user
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetLicenseType")]
        public async Task<ActionResult<IEnumerable<LicenseType>>> GetLicenseType()
        {
            return await _us.GetLicenseType();
        }
    }
}
