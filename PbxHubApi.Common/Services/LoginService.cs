using Microsoft.EntityFrameworkCore;
using PbxHubApi.Common.Databases.Microsoft.Pbx.Data;
using PbxHubApi.Common.Databases.Microsoft.Pbx.Models;
using PbxHubApi.Common.Dto;
using PbxHubApi.Common.UserModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHubApi.Common.Services
{
    public class LoginService
    {
        private readonly CdynePBXContext _context;

        public LoginService(CdynePBXContext context)
        {
            _context = context;
        }

        //public async Task<LoginUserDto> GetLoginUser(int userid)
        //{
        //    try
        //    {
        //        var luser = await _context.LoginUsers.Where(x => x.UserId == userid).FirstOrDefaultAsync();

        //        if (luser == default)
        //        {
        //            return Unauthorized($"Invalid Email");
        //        }

        //        if (!luser.Locked)
        //        {
        //            luser.LastLogin = DateTime.UtcNow;
        //            if (!AuthService.VerifyPassword(loginuser.password, luser.Hash, luser.Salt))
        //            {
        //                luser.BadAttempts = luser.BadAttempts == null ? luser.BadAttempts = 1 : luser.BadAttempts++;
        //                if (luser.BadAttempts >= 5)
        //                {
        //                    luser.Locked = true;
        //                }
        //                _context.Entry(luser).State = EntityState.Modified;
        //                await _context.SaveChangesAsync();
        //                return Unauthorized($"Invalid Password");
        //            }

        //            var user = await _context.PhoneUsers.Where(x => x.UserId == luser.UserId).FirstOrDefaultAsync();

        //            var authinfo = AuthService.Login(loginuser.email);

        //            _context.Entry(luser).State = EntityState.Modified;
        //            if (!string.IsNullOrEmpty(authinfo.ErrorMsg))
        //            {
        //                return Unauthorized(authinfo.ErrorMsg);
        //            }
        //            user.AuthToken = authinfo.AuthToken;
        //            user.AuthExpire = authinfo.AuthExpire;
        //            _context.Entry(user).State = EntityState.Modified;
        //            await _context.SaveChangesAsync();
        //            return LoginUserDto.PhoneUserToDto(user, luser);
        //        }
        //        else
        //        {
        //            return Unauthorized($"Account Locked Please Contact Your Administrator");
        //        }
        //    }
        //    catch (DbUpdateConcurrencyException)
        //    {

        //        return NotFound(); //TODO: Lets change this error

        //        throw;

        //    }
        //}

        public async Task<(bool, string, LoginUserDto)> Login(LoginInfo loginuser)
        {
            try
            {

                var luser = await _context.LoginUsers.Where(x => x.Email == loginuser.email).FirstOrDefaultAsync();

                if (luser == default)
                {
                    return (false, "Invalid Email", new LoginUserDto());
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
                        return (false, "Invalid Password", new LoginUserDto());
                    }

                    var user = await _context.PhoneUsers.Where(x => x.UserId == luser.UserId).FirstOrDefaultAsync();

                    var authinfo = AuthService.Login(loginuser.email);

                    _context.Entry(luser).State = EntityState.Modified;
                    if (!string.IsNullOrEmpty(authinfo.ErrorMsg))
                    {
                        return (false, authinfo.ErrorMsg, new LoginUserDto());
                    }
                    user.AuthToken = authinfo.AuthToken;
                    user.AuthExpire = authinfo.AuthExpire;
                    _context.Entry(user).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                    return (true, default, LoginUserDto.PhoneUserToDto(user, luser));
                }
                else
                {
                    return (false, "Account Locked Please Contact Your Administrator", new LoginUserDto());
                }
            }
            catch (DbUpdateConcurrencyException)
            {

                return (false, "db error", new LoginUserDto()); //TODO: Lets change this error

                throw;

            }
        }

        public async Task<bool> ChangePasswordUser(LoginInfo li)
        {
            try
            {
                var luser = await _context.LoginUsers.Where(x => x.Email == li.email).FirstOrDefaultAsync();
                if (AuthService.VerifyPassword(li.password, luser.Hash, luser.Salt))
                {
                    var hash = AuthService.GeneratePasswordHash(li.NewPassword, out byte[] salt);
                    luser.Hash = hash;
                    luser.Salt = salt;
                    luser.Locked = false;
                    luser.ChangePasswordPrompt = false;
                    _context.Entry(luser).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (DbUpdateConcurrencyException)
            {

                return false;
                throw;

            }
        }

        public async Task<bool> SetUserPassword(int id, LoginInfo li)
        {
            try
            {
                var luser = await _context.LoginUsers.Where(x => x.UserId == id).FirstOrDefaultAsync();
                var hash = AuthService.GeneratePasswordHash(li.NewPassword, out byte[] salt);
                luser.Hash = hash;
                luser.Salt = salt;
                luser.ChangePasswordPrompt = true;
                _context.Entry(luser).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return true;

            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

        public bool LoginUserExists(string email)
        {
            return _context.LoginUsers.Where(x => x.Email == email).Any();
        }

    }
}
