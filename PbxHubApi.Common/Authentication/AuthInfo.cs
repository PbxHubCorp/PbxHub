using System;

namespace PbxHubApi.Common.Authentication
{
    public class AuthInfo
    {
        public string AuthToken { get; set; }
        public DateTime AuthExpire { get; set; }
        public string ErrorMsg { get; set; }
    }
}
