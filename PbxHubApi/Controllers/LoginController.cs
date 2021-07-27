using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PbxHubApi.Common.Databases.Microsoft.Pbx.Data;
using PbxHubApi.Common.Databases.Microsoft.Pbx.Models;
using PbxHubApi.Common.Dto;
using PbxHubApi.Common.Services;
using PbxHubApi.Common.UserModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PbxHubApi.Controllers
{
    //[Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly CdynePBXContext _context;
        private readonly LoginService _ls;

        public LoginController(CdynePBXContext context)
        {
            _context = context;
            _ls = new LoginService(context);
        }

        /// <summary>
        /// Initial User Login. The object this returns contains a token that will eventually need to be used for all api requests made while logged in. 
        /// </summary>
        /// <param name="loginuser"></param>
        /// <returns></returns>
        [Route("api/Login")]
        [HttpPost]
        public async Task<ActionResult<LoginUserDto>> Login(LoginInfo loginuser)
        {
            try
            {
                var luser = await _context.LoginUsers.Where(x => x.Email == loginuser.email).FirstOrDefaultAsync();

                if (luser == default)
                {
                    return Unauthorized($"Invalid Email");
                }

                if (!luser.Locked)
                {
                    luser.LastLogin = DateTime.UtcNow;
                    if (!AuthService.VerifyPassword(loginuser.password, luser.Hash, luser.Salt))
                    {
                        luser.BadAttempts = luser.BadAttempts == null ? luser.BadAttempts = 1 : luser.BadAttempts++;
                        if (luser.BadAttempts >= 5)
                        {
                            luser.Locked = true;
                        }
                        _context.Entry(luser).State = EntityState.Modified;
                        await _context.SaveChangesAsync();
                        return Unauthorized($"Invalid Password");
                    }

                    var user = await _context.PhoneUsers.Where(x => x.UserId == luser.UserId).FirstOrDefaultAsync();

                    var authinfo = AuthService.Login(loginuser.email);

                    _context.Entry(luser).State = EntityState.Modified;
                    if (!string.IsNullOrEmpty(authinfo.ErrorMsg))
                    {
                        return Unauthorized(authinfo.ErrorMsg);
                    }
                    user.AuthToken = authinfo.AuthToken;
                    user.AuthExpire = authinfo.AuthExpire;
                    _context.Entry(user).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                    return LoginUserDto.PhoneUserToDto(user, luser);
                }
                else
                {
                    return Unauthorized($"Account Locked Please Contact Your Administrator");
                }
            }
            catch (DbUpdateConcurrencyException)
            {

                return NotFound(); //TODO: Lets change this error

                throw;

            }
        }

        /// <summary>
        /// This Method is for refreshing the authtoken if it has not expired yet.
        /// <param name="loginuser"></param>
        /// <returns></returns>
        [Route("api/RefreshToken")]
        [HttpPut]
        public async Task<ActionResult<LoginUserDto>> RefreshAuthToken(LoginUserDto loginuser)
        {
            try
            {
                var luser = await _context.LoginUsers.Where(x => x.Email == loginuser.Email).FirstOrDefaultAsync();

                if (luser == default)
                {
                    return Unauthorized($"Invalid Email");
                }

                var user = _context.PhoneUsers.Where(x => x.UserId == luser.UserId).FirstOrDefault();
                if (user == default)
                {
                    return Unauthorized($"Invalid Email");
                }
                if (user.AuthToken != loginuser.AuthToken)
                {
                    return Unauthorized($"Invalid Token");
                }
                if (loginuser.AuthExpire < DateTime.Now)
                {
                    return Unauthorized($"Token Has already Expired Please login Again");
                }
                var authinfo = AuthService.RefreshToken(loginuser.Email, loginuser.AuthToken);
                if (!string.IsNullOrEmpty(authinfo.ErrorMsg))
                {
                    return Unauthorized(authinfo.ErrorMsg);
                }
                user.AuthToken = authinfo.AuthToken;
                user.AuthExpire = authinfo.AuthExpire;
                _context.Entry(user).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return LoginUserDto.PhoneUserToDto(user);
            }
            catch (DbUpdateConcurrencyException)
            {

                return NotFound(); //TODO: Lets change this error

                throw;

            }
        }

        /// <summary>
        /// This will save the users light or dark mode preferances.
        /// </summary>
        /// <param name="loginuser"></param>
        /// <returns></returns>
        [Route("api/ChangeTheme")]
        [HttpPut]
        public async Task<ActionResult<LoginUserDto>> ChangeTheme(LoginUserDto loginuser)
        {
            try
            {
                var luser = await _context.LoginUsers.Where(x => x.UserId == loginuser.UserId).FirstOrDefaultAsync();
                if (luser == default)
                {
                    return Unauthorized($"Invalid User");
                }

                var user = _context.PhoneUsers.AsNoTracking().Where(x => x.UserId == luser.UserId).FirstOrDefault();
                if (loginuser.DarkMode == luser.Darkmode)
                {
                    return LoginUserDto.PhoneUserToDto(user, luser);
                }
                else
                {
                    luser.Darkmode = loginuser.DarkMode;
                    _context.Entry(luser).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                    return LoginUserDto.PhoneUserToDto(user, luser);
                }
            }
            catch (DbUpdateConcurrencyException)
            {

                return NotFound(); //TODO: Lets change this error

                throw;

            }
        }

        /// <summary>
        /// Allows the user to change their own password
        /// </summary>
        /// <param name="loginInfo"></param>
        /// <returns></returns>
        [Route("api/ChangePasswordUser")]
        [HttpPut]
        public async Task<ActionResult> ChangePassword(LoginInfo loginInfo)
        {
            try
            {
                //AUTH Need to verify tokan claims match user info
                
                if (!_ls.LoginUserExists(loginInfo.email))
                {
                    return Unauthorized($"Invalid User");
                }
                if (string.IsNullOrEmpty(loginInfo.password))
                {
                    return Unauthorized($"Must Specify Current Password");
                }
                if (string.IsNullOrEmpty(loginInfo.NewPassword))
                {
                    return Unauthorized($"Must Specify New Password");
                }
                if (string.IsNullOrEmpty(loginInfo.email))
                {
                    return Unauthorized($"Must Specify Email");
                }
                if (!AuthService.IsValidEmail(loginInfo.email))
                {
                    return Unauthorized($"Invalid Email Format");
                }

                if (await _ls.ChangePasswordUser(loginInfo))
                {
                    return NoContent();
                }
                else
                {
                    return Unauthorized($"Current Password Is Not Valid");
                }

            }
            catch (DbUpdateConcurrencyException)
            {

                return NotFound(); //TODO: Lets change this error

                throw;

            }
        }

        /// <summary>
        /// Allows An Administrator to set a users password
        /// only loginInfo.Email and loginInfo.NewPassword should be specified.
        /// </summary>
        /// <param name="userid"></param>
        /// <param name="loginInfo"></param>
        /// <returns></returns>
        [Route("api/SetUserPassword/{userid}")]
        [HttpPut]
        public async Task<ActionResult> SetUserPassword(int userid, LoginInfo loginInfo)
        {
            try
            {
                //AUTH Need to verify tokan claims match user info

                if (!_ls.LoginUserExists(loginInfo.email))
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
                if (!AuthService.IsValidEmail(loginInfo.email))
                {
                    return Unauthorized("Invalid Email Format");
                }

                if (await _ls.SetUserPassword(userid, loginInfo))
                {
                    return NoContent();
                }
                else
                {
                    return Unauthorized("Error");
                }

            }
            catch (DbUpdateConcurrencyException)
            {
                return NotFound(); //TODO: Lets change this error
            }
        }

        /// <summary>
        /// Returns a list of the permission levels
        /// </summary>
        /// <returns></returns>
        [Route("api/Authlevels")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuthLevel>>> GetAuthLevels()
        {
            return await _context.AuthLevels.ToListAsync();
        }
    }
}
