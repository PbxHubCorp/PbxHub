using PbxHub.Common.Shared;

namespace PbxHub.Admin.App.Routes
{
    public static class NumberRoutesEndpoints
    {
        private const string NumberRoutesApiUrlBase = @"/api/NumberRoutes";

        public static string Create(int clientId) =>
            $"{NumberRoutesApiUrlBase}/{clientId}";

        public static string Get(int numberRouteId) =>
            $"{NumberRoutesApiUrlBase}/{numberRouteId}";

        public static string GetEligiblePhoneNumbers(int clientId, ListParameters param) =>
            $"{NumberRoutesApiUrlBase}/EligiblePhoneNumbers/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string GetEligibleFirstUsers(int clientId, ListParameters param) =>
            $"{NumberRoutesApiUrlBase}/EligibleFirstUsers/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";
    }
}
