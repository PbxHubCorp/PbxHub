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
using PbxHubApi.Wrappers;
using PbxHubApi.Common.Authentication;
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
        public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginInfo loginInfo)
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

                var authResponse = await GenerateJwtToken(phoneUserDto);

                return Ok(authResponse);
            }
            catch (Exception ex)
            {
                return Unauthorized(ex.Message); //TODO: Lets change this error
                throw;
            }
        }

        /// <summary>
        /// Refresh the token
        /// </summary>
        /// <param name="tokenRequest"></param>
        /// <returns></returns>
        [Route("RefreshToken")]
        [HttpPost]
        public async Task<ActionResult<AuthResponse>> RefreshToken([FromBody] TokenRequest tokenRequest)
        {
            if (ModelState.IsValid)
            {
                var res = await VerifyToken(tokenRequest);

                if (res == null)
                {
                    return BadRequest();
                }

                return Ok(res);
            }

            return BadRequest();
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

        private async Task<AuthResponse> GenerateJwtToken(LoginUserDto userDto)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var userRole = Enum.GetName(typeof(UserRole), userDto.AuthLevel);

            var claims = new[]
            {
                    new Claim(ClaimTypes.Name, $"{userDto.FirstName} {userDto.LastName}"),
                    new Claim(ClaimTypes.Email, userDto.Email),
                    new Claim(ClaimTypes.Role, userRole),
                    new Claim("UserId", userDto.UserId.ToString()),
                    new Claim("DarkMode", userDto.DarkMode.ToString()),
                    new Claim("ChangePassword", userDto.PasswordChangeRequired.ToString()),
                    new Claim("ClientId", userDto.ClientId.ToString()),
                    new Claim("AuthLevel", userDto.AuthLevel.ToString())
                };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:ValidIssuer"],
                audience: _config["Jwt:ValidAudience"],
                expires: DateTime.UtcNow.AddHours(12),
                claims: claims,
                signingCredentials: credentials);

            var jwtToken = new JwtSecurityTokenHandler().WriteToken(token);

            var refreshToken = new RefreshToken()
            {
                Id = default,
                JwtId = token.Id,
                IsUsed = false,
                UserId = userDto.UserId,
                AddedDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddHours(12),
                IsRevoked = false,
                Token = RandomString(25) + Guid.NewGuid()
            };

            await _auths.SaveRefreshToken(refreshToken);

            return new AuthResponse()
            {
                Token = jwtToken,
                Expiration = token.ValidTo,
                RefreshToken = refreshToken.Token,
                Success = true
            };
        }

        private async Task<AuthResponse> VerifyToken(TokenRequest tokenRequest)
        {
            var jwtTokenHandler = new JwtSecurityTokenHandler();

            var tokenValidationParameters = new TokenValidationParameters()
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateIssuerSigningKey = true,
                ValidateLifetime = true,
                ValidAudience = _config["JWT:ValidAudience"],
                ValidIssuer = _config["JWT:ValidIssuer"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]))
            };

            try
            {
                var principal = jwtTokenHandler.ValidateToken(tokenRequest.Token, tokenValidationParameters, out var validatedToken);

                if (validatedToken is JwtSecurityToken jwtSecurityToken)
                {
                    var result = jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase);

                    if (result == false)
                    {
                        return null;
                    }
                }

                var utcExpiryDate = long.Parse(principal.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Exp).Value);

                var expDate = UnixTimeStampToDateTime(utcExpiryDate);

                if (expDate > DateTime.UtcNow)
                {
                    return new AuthResponse()
                    {
                        Errors = new List<string>() { "We cannot refresh this since the token has not expired" },
                        Success = false
                    };
                }

                var storedRefreshToken = await _auths.GetRefreshToken(tokenRequest.RefreshToken);

                if (storedRefreshToken == null)
                {
                    return new AuthResponse()
                    {
                        Errors = new List<string>() { "refresh token doesnt exist" },
                        Success = false
                    };
                }

                if (storedRefreshToken.IsUsed)
                {
                    return new AuthResponse()
                    {
                        Errors = new List<string>() { "token has been used" },
                        Success = false
                    };
                }

                var jti = principal.Claims.SingleOrDefault(x => x.Type == JwtRegisteredClaimNames.Jti).Value;

                if (storedRefreshToken.JwtId != jti)
                {
                    return new AuthResponse()
                    {
                        Errors = new List<string>() { "the token doesn't mateched the saved token" },
                        Success = false
                    };
                }

                storedRefreshToken.IsUsed = true;
                await _auths.UpdateRefreshToken(storedRefreshToken);

                var luser = await _auths.GetLoginUserByUserId(storedRefreshToken.UserId);
                var user = await _auths.GetPhoneUserById(storedRefreshToken.UserId);
                var phoneUserDto = LoginUserDto.PhoneUserToDto(user, luser);

                return await GenerateJwtToken(phoneUserDto);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        private string RandomString(int length)
        {
            var random = new Random();
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, length)
            .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private DateTime UnixTimeStampToDateTime(double unixTimeStamp)
        {
            // Unix timestamp is seconds past epoch
            System.DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
            dtDateTime = dtDateTime.AddSeconds(unixTimeStamp).ToUniversalTime();
            return dtDateTime;
        }
    }
}
