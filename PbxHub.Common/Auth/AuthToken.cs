using System.Collections.Generic;

namespace PbxHub.Common.Auth
{
    public class AuthToken
    {
        public string token { get; set; }
        public string refreshToken { get; set; }
        public string expiration { get; set; }
        public bool darkMode { get; set; }
        public bool success { get; set; }
        List<string> errors { get; set; }
    }
}
