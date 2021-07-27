using PbxHubApi.Common.Databases.Microsoft.Pbx.Models;
using System;
using System.Collections.Generic;

namespace PbxHubApi.Common.Dto
{

    public class LoginUserDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int UserId { get; set; }
        public string Email { get; set; }
        public int AuthLevel { get; set; }
        public string AuthToken { get; set; }
        public DateTime AuthExpire { get; set; }
        public int ClientId { get; set; }
        public bool Locked { get; set; }
        public bool DarkMode { get; set; }
        public bool PasswordChangeRequired { get; set; }
        public int AttemptsRemaining { get; set; }

        public static LoginUserDto PhoneUserToDto(PhoneUser p) =>
           new LoginUserDto
           {
               FirstName = p.FirstName,
               LastName = p.LastName,
               Email = p.Email,
               AuthLevel = p.AuthLevel,
               AuthToken = p.AuthToken,
               AuthExpire = (DateTime)p.AuthExpire,
               ClientId = (int)p.ClientId
           };

        public static LoginUserDto PhoneUserToDto(PhoneUser p, LoginUser u) =>
          new LoginUserDto
          {
              FirstName = p.FirstName,
              LastName = p.LastName,
              UserId = u.UserId,
              Email = p.Email,
              AuthLevel = u.AuthLevel,
              AuthToken = p.AuthToken,
              AuthExpire = (DateTime)p.AuthExpire,
              ClientId = (int)p.ClientId,
              Locked = u.Locked,
              DarkMode = u.Darkmode,
              PasswordChangeRequired = u.ChangePasswordPrompt,
              AttemptsRemaining = (int)(5 - u.BadAttempts),
          };
    }

}
