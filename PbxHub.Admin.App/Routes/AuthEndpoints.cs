using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHub.Admin.App.Routes
{
    public static class AuthEndpoints
    {
        public const string AuthApiUrlBase = @"/api/Auth";
        public static string GetAuthLevels() => $"{AuthApiUrlBase}/AuthLevels";
    }
}
