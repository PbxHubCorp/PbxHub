using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHub.Admin.App.Routes
{
    public static class UsersEndpoints
    {
        public const string UsersApiUrlBase = @"/api/Users";
        public static string Create(int clientId) => $"{UsersApiUrlBase}/{clientId}";
        public static string Get(int userId) => $"{UsersApiUrlBase}/{userId}";
        public static string GetLicenseTypes() => $"{UsersApiUrlBase}/LicenseTypes";
    }
}
