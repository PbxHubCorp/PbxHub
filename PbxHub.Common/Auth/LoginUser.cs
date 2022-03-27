using System;

namespace PbxHub.Common.Auth
{
    public class LoginUser
    {
        public string firstName { get; set; }
        public string lastName { get; set; }
        public int userId { get; set; }
        public string email { get; set; }
        public int authLevel { get; set; }
        public string authToken { get; set; }
        public DateTime authExpire { get; set; }
        public int clientId { get; set; }
        public bool locked { get; set; }
        public bool darkMode { get; set; }
        public bool passwordChangeRequired { get; set; }
        public int attemptsRemaining { get; set; }
    }
}