using System;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PbxHubApi.Common.Authentication;
using PbxHubApi.Common.UserModels;
using PbxHubApi.Database.Contexts;

namespace PbxHubApi.Helpers
{
    public static class AuthHelper
    {
        private const int SaltSize = 32;
        private const int HashSize = 32;
        private const int IterationCount = 10000;

        public static byte[] GeneratePasswordHash(string password, out byte[] salt)
        {
            using (Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(password, SaltSize))
            {
                rfc2898DeriveBytes.IterationCount = IterationCount;
                byte[] hashData = rfc2898DeriveBytes.GetBytes(HashSize);
                byte[] saltData = rfc2898DeriveBytes.Salt;
                salt = saltData;
                return hashData;
            }
        }

        public static bool VerifyPassword(string password, byte[] passHash, byte[] passsalt)
        {
            var salt = Convert.ToBase64String(passsalt);
            var hash = Convert.ToBase64String(passHash);
            using (Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(password, SaltSize))
            {
                rfc2898DeriveBytes.IterationCount = IterationCount;
                rfc2898DeriveBytes.Salt = Convert.FromBase64String(salt);
                byte[] hashData = rfc2898DeriveBytes.GetBytes(HashSize);
                return Convert.ToBase64String(hashData) == hash;
            }
        }

        public static async Task<(bool, string)> CheckPermissions(LoginInfo logininfo, int permissionlevel, CdynePBXContext _context)
        {
            var luser = await _context.LoginUsers.Where(x => x.Email == logininfo.email).FirstOrDefaultAsync();

            if (!VerifyPassword(logininfo.password, luser.Hash, luser.Salt))
            {
                return (false, "Invalid Password");
            }

            if (luser.AuthLevel <= permissionlevel.GetHashCode())
            {
                return (true, "User Has Permission");
            }
            else
            {
                return (false, "User Does Not Have Permission");
            }
        }

        public static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        public static AuthInfo Login(string email)
        {
            return new AuthInfo
            {
                AuthToken = "token-" + email,
                AuthExpire = DateTime.Now.AddDays(1)
            };
        }

        public static AuthInfo RefreshToken(string email, string oldtoken)
        {
            if (oldtoken != "token-" + email)
            {
                return new AuthInfo
                {
                    ErrorMsg = "Invalid Token"
                };
            }
            else
            {
                return new AuthInfo
                {
                    AuthToken = "token" + email,
                    AuthExpire = DateTime.Now.AddDays(1)
                };
            }
        }
    }
}
