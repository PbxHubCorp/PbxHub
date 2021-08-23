using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Configuration;
using PbxHubApi.Helpers;
using PbxHubApi.Services;
using PbxHubApi.Common.DtoModels;
using PbxHubApi.Common.UserModels;
using PbxHubApi.Database.Contexts;
using PbxHubApi.Database.PbxModels;
using System.Security.Claims;

namespace PbxHubApi.Controllers
{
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

        [Route("Login")]
        [HttpPost]
        public async Task<ActionResult<LoginUserDto>> Login(LoginInfo loginInfo)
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

                var claims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.GivenName, user.FirstName),
                    new Claim(JwtRegisteredClaimNames.FamilyName, user.LastName),
                    new Claim(JwtRegisteredClaimNames.Email, user.Email),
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
    }
}
