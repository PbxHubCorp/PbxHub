using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PbxHubApi.Wrappers
{
    public class AuthResponse
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public DateTime Expiration { get; set; }
        public bool DarkMode { get; set; }
        public bool Success { get; set; }
        public List<string> Errors { get; set; }
    }
}
