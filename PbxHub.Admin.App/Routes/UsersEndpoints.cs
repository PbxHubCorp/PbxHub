using PbxHub.Common.Shared;

namespace PbxHub.Admin.App.Routes
{
    public static class UsersEndpoints
    {
        private const string UsersApiUrlBase = @"/api/Users";

        public static string GetUsers(ListParameters param) =>
            $"{UsersApiUrlBase}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string Create(int clientId) =>
            $"{UsersApiUrlBase}/{clientId}";

        public static string Get(int userId) =>
            $"{UsersApiUrlBase}/{userId}";

        public static string GetWebPhoneInfo(int userId) =>
            $"{UsersApiUrlBase}/WebPhoneInfo/{userId}";

        public static string GetLicenseTypes() =>
            $"{UsersApiUrlBase}/LicenseTypes";

        public static string GetUserQueues(int userId, ListParameters param) =>
            $"{UsersApiUrlBase}/Queues/{userId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";
    }
}
