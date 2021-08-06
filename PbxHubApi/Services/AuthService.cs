using System;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PbxHubApi.Common.Common;
using PbxHubApi.Common.UserModels;
using PbxHubApi.Models.Contexts;

namespace PbxHubApi.Services
{
    public static class AuthService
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
                //salt = Convert.ToBase64String(saltData);
                // return Convert.ToBase64String(hashData);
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

        public static bool CheckPermissions(LoginInfo logininfo, int permissionlevel, CdynePBXContext _context, out string message)
        {
            var luser = _context.LoginUsers.Where(x => x.Email == logininfo.email).FirstOrDefault();

            if (!VerifyPassword(logininfo.password, luser.Hash, luser.Salt))
            {
                message = "Invalid Password";
                return false;
            }

            if (luser.AuthLevel <= permissionlevel)
            {
                message = "User Has Permission";
                return true;
            }
            else
            {
                message = "User Does Not Have Permission";
                return false;
            }

        }

        //public static byte[] Hash(string value, byte[] salt)
        //{
        //    return Hash(Encoding.UTF8.GetBytes(value), salt);
        //}

        //public static byte[] Hash(byte[] value, byte[] salt)
        //{
        //    byte[] saltedValue = value.Concat(salt).ToArray();
        //    // Alternatively use CopyTo.
        //    //var saltedValue = new byte[value.Length + salt.Length];
        //    //value.CopyTo(saltedValue, 0);
        //    //salt.CopyTo(saltedValue, value.Length);

        //    return new SHA256Managed().ComputeHash(saltedValue);
        //}

        //public bool ConfirmPassword(string password, _passworsalt)
        //{
        //    byte[] passwordHash = Hash(password, _passwordSalt);

        //    return _passwordHash.SequenceEqual(passwordHash);
        //}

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
