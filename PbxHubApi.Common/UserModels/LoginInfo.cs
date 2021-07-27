using System.Runtime.InteropServices;

namespace PbxHubApi.Common.UserModels
{
    public class LoginInfo
    {
        public string email { get; set; }
        public string password { get; set; }
        public string NewPassword { get; set; }
    }
}
