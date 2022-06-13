using PbxHub.Shared;
using System;

namespace PbxHub.Admin.App.Routes
{
    public static class UsersEndpoints
    {
        private const string ApiUrlBase = @"/api/Users";

        public static string GetUsers(ListParameters param) =>
            $"{ApiUrlBase}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchText}";

        public static string Create(int clientId) =>
            $"{ApiUrlBase}/{clientId}";

        public static string Get(int userId) =>
            $"{ApiUrlBase}/{userId}";

        public static string GetWebPhoneInfo(int userId) =>
            $"{ApiUrlBase}/WebPhoneInfo/{userId}";

        public static string GetLicenseTypes() =>
            $"{ApiUrlBase}/LicenseTypes";

        public static string GetUserQueues(int userId, ListParameters param) =>
            $"{ApiUrlBase}/Queues/{userId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchText}";

        public static string GetCallForwardingDestinationTypes() =>
             $"{ApiUrlBase}/CallForwardDestinationTypes";

        internal static string ResetVoiceMailPin(int userId) =>
            $"{ApiUrlBase}/ResetVoiceMailPin/{userId}";
    }
}
