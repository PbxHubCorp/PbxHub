using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Configuration;
using PbxHubApi.Common.Constants;
using PbxHubApi.Services;
using PbxHubApi.Common.DtoModels;
using PbxHubApi.Common.UserModels;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Auth Controller
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auths;
        private readonly IConfiguration _config;

        public AuthController(IAuthService auths, IConfiguration config)
        {
            _auths = auths;
            _config = config;
        }

        /// <summary>
        /// Initial User Login. The object this returns JWT token that will be eventually need to be used for all api requests made while logged in. 
        /// </summary>
        /// <param name="loginInfo"></param>
        /// <returns></returns>
        [Route("Login")]
        [HttpPost]
        public async Task<ActionResult> Login([FromBody] LoginInfo loginInfo)
        {
            try
            {
                var (ret, message, luser) = await _auths.CheckCredentials(loginInfo);

                if (ret == false)
                {
                    return Unauthorized(message);
                }

                var user = await _auths.GetPhoneUserById(luser.UserId);
                var phoneUserDto = LoginUserDto.PhoneUserToDto(user, luser);

                var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
                var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

                var userRole = Enum.GetName(typeof(UserRole), phoneUserDto.AuthLevel);

                var claims = new[]
                {
                    new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, userRole),
                    new Claim("UserId", phoneUserDto.UserId.ToString()),
                    new Claim("DarkMode", phoneUserDto.DarkMode.ToString()),
                    new Claim("ChangePassword", phoneUserDto.PasswordChangeRequired.ToString()),
                    new Claim("ClientId", phoneUserDto.ClientId.ToString()),                    
                    new Claim("AuthLevel", phoneUserDto.AuthLevel.ToString())
                };

                var token = new JwtSecurityToken(
                    issuer: _config["Jwt:ValidIssuer"],
                    audience: _config["Jwt:ValidAudience"],
                    expires: DateTime.Now.AddHours(12),
                    claims: claims,
                    signingCredentials: credentials);

                return Ok(new
                {
                    token = new JwtSecurityTokenHandler().WriteToken(token),
                    expiration = token.ValidTo
                });
            }
            catch (Exception ex)
            {
                return Unauthorized(ex.Message); //TODO: Lets change this error
                throw;
            }
        }

        /// <summary>
        /// This will save the users light or dark mode preferances.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="darkMode"></param>
        /// <returns></returns>
        [Route("ChangeTheme/{userId}")]
        [HttpPost]
        public async Task<ActionResult> ChangeTheme(int userId, [FromQuery] bool darkMode)
        {
            return await _auths.ChangeTheme(userId, darkMode) ? Ok() : BadRequest();
        }

        /// <summary>
        /// Allows the user to change their own password
        /// </summary>
        /// <param name="loginInfo"></param>
        /// <returns></returns>
        [Route("ChangePasswordUser")]
        [HttpPost]
        public async Task<ActionResult> ChangePassword([FromBody] LoginInfo loginInfo)
        {
            var luser = await _auths.GetLoginUserByEmail(loginInfo.email);

            if (luser ==  null)
            {
                return Unauthorized($"Invalid Email");
            }

            if (string.IsNullOrEmpty(loginInfo.password))
            {
                return Unauthorized($"Must Specify Current Password");
            }

            if (string.IsNullOrEmpty(loginInfo.NewPassword))
            {
                return Unauthorized($"Must Specify New Password");
            }

            return await _auths.ChangePassword(loginInfo) ? NoContent() : Unauthorized($"Current Password Is Not Valid");
        }

        /// <summary>
        /// Allows An Administrator to set a users password, only loginInfo.Email and loginInfo.NewPassword should be specified.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="loginInfo"></param>
        /// <returns></returns>
        [Route("SetUserPassword/{userId}")]
        [HttpPut]
        public async Task<ActionResult> SetUserPassword(int userId, [FromBody] LoginInfo loginInfo)
        {
            var luser = await _auths.GetLoginUserByEmail(loginInfo.email);

            if (luser == null)
            {
                return Unauthorized("Portal User Does not Exist");
            }

            if (string.IsNullOrEmpty(loginInfo.NewPassword))
            {
                return Unauthorized("Must Specify New Password");
            }
            if (string.IsNullOrEmpty(loginInfo.email))
            {
                return Unauthorized("Must Specify Email");
            }

            return await _auths.SetUserPassword(userId, loginInfo) ? NoContent() : Unauthorized("Error");
        }

        /// <summary>
        /// Returns a list of the permission levels
        /// </summary>
        /// <returns></returns>
        [Route("AuthLevels")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuthLevel>>> GetAuthLevels()
        {
            var authLevels = await _auths.GetAuthLevels();
            return authLevels.ToList();
        }
    }
}
