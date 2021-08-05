using System;

namespace PbxHubApi.Common.Common
{
    public class AuthInfo
    {
        public string AuthToken { get; set; }
        public DateTime AuthExpire { get; set; }
        public string ErrorMsg { get; set; }
    }
}
