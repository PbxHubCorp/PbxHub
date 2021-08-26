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

namespace PbxHubApi.Services
{
    public interface IAuthService
    {
        Task<LoginUser> GetLoginUserByEmail(string email);
        Task<LoginUser> GetLoginUserByUserId(int userId);
        Task<PhoneUser> GetPhoneUserById(int id);
        Task<(bool, string, LoginUser)> CheckCredentials(LoginInfo loginInfo);
        Task<bool> ChangeTheme(int userId, bool darkMode);
        Task<bool> ChangePassword(LoginInfo loginInfo);
        Task<bool> SetUserPassword(int userId, LoginInfo loginInfo);
        Task<IEnumerable<AuthLevel>> GetAuthLevels();
        Task SaveRefreshToken(RefreshToken refreshToken);
        Task<RefreshToken> GetRefreshToken(string refreshToken);
        Task UpdateRefreshToken(RefreshToken refreshToken);
    }

    public class AuthService : IAuthService
    {
        private readonly CdynePBXContext _context;

        public AuthService(CdynePBXContext context)
        {
            _context = context;
        }

        public async Task<LoginUser> GetLoginUserByEmail(string email)
        {
            return await _context.LoginUsers
                .Where(x => x.Email == email)
                .FirstOrDefaultAsync();
        }

        public async Task<LoginUser> GetLoginUserByUserId(int userId)
        {
            return await _context.LoginUsers
                .Where(x => x.UserId == userId)
                .FirstOrDefaultAsync();
        }

        public async Task<PhoneUser> GetPhoneUserById(int id)
        {
            return await _context.PhoneUsers
                .Where(x => x.UserId == id)
                .FirstOrDefaultAsync();
        }

        public async Task<(bool, string, LoginUser)> CheckCredentials(LoginInfo loginInfo)
        {
            var loginUser = await _context.LoginUsers
                .Where(x => x.Email == loginInfo.email)
                .FirstOrDefaultAsync();

            if (loginUser == null || loginUser == default)
            {
                return (false, "Invalid Email", null);
            }

            if (loginUser.Locked)
            {
                return (false, "Invalid User", null);
            }

            loginUser.LastLogin = DateTime.UtcNow;

            if (!AuthHelper.VerifyPassword(loginInfo.password, loginUser.Hash, loginUser.Salt))
            {
                loginUser.BadAttempts = loginUser.BadAttempts == null ? 1 : loginUser.BadAttempts++;
                if (loginUser.BadAttempts >= 5)
                {
                    loginUser.Locked = true;
                }
                _context.Entry(loginUser).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return (false, "Invalid Password", null);
            }

            return (true, "Success", loginUser);
        }

        public async Task<bool> ChangeTheme(int userId, bool darkMode)
        {
            try
            {
                var luser = await _context.LoginUsers
                    .Where(x => x.UserId == userId)
                    .FirstOrDefaultAsync();

                if (luser == default)
                {
                    return false;
                }

                luser.Darkmode = darkMode;
                _context.Entry(luser).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
                throw;
            }
        }

        public async Task<bool> ChangePassword(LoginInfo loginInfo)
        {
            try
            {
                var luser = await _context.LoginUsers
                    .Where(x => x.Email == loginInfo.email)
                    .FirstOrDefaultAsync();

                if (AuthHelper.VerifyPassword(loginInfo.password, luser.Hash, luser.Salt))
                {
                    var hash = AuthHelper.GeneratePasswordHash(loginInfo.NewPassword, out byte[] salt);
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

        public async Task<bool> SetUserPassword(int userId, LoginInfo loginInfo)
        {
            try
            {
                var luser = await _context.LoginUsers
                    .Where(x => x.UserId == userId)
                    .FirstOrDefaultAsync();

                var hash = AuthHelper.GeneratePasswordHash(loginInfo.NewPassword, out byte[] salt);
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

        public async Task<IEnumerable<AuthLevel>> GetAuthLevels()
        {
            return await _context.AuthLevels.ToListAsync();
        }

        public async Task SaveRefreshToken(RefreshToken refreshToken)
        {
            try
            {
                await _context.RefreshTokens.AddAsync(refreshToken);
                await _context.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                return;
            }
            
        }

        public async Task<RefreshToken> GetRefreshToken(string refreshToken)
        {
            var storedRefreshToken = await _context.RefreshTokens
                .FirstOrDefaultAsync(x => x.Token == refreshToken);

            return storedRefreshToken;
        }

        public async Task UpdateRefreshToken(RefreshToken refreshToken)
        {
            _context.RefreshTokens.Update(refreshToken);
            await _context.SaveChangesAsync();
        }
    }
}
