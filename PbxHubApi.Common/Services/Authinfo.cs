using System;

namespace PbxHubApi.Common.Services
{
    public class Authinfo
    {
        public string AuthToken { get; set; }
        public DateTime AuthExpire { get; set; }
        public string ErrorMsg { get; set; }
    }
}
