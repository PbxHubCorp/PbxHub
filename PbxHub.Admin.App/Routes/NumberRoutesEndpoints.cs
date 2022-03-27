using PbxHub.Common.Shared;

namespace PbxHub.Admin.App.Routes
{
    public static class NumberRoutesEndpoints
    {
        private const string ApiUrlBase = @"/api/NumberRoutes";

        public static string Create(int clientId) =>
            $"{ApiUrlBase}/{clientId}";

        public static string Get(int numberRouteId) =>
            $"{ApiUrlBase}/{numberRouteId}";

        public static string Update(int numberRouteId) =>
            $"{ApiUrlBase}/{numberRouteId}";

        public static string Delete(int numberRouteId) =>
            $"{ApiUrlBase}/{numberRouteId}";

        public static string GetEligiblePhoneNumbers(int clientId, ListParameters param) =>
            $"{ApiUrlBase}/EligiblePhoneNumbers/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string GetEligibleDefaultRouteNumbers(int clientId)
            => $"{ApiUrlBase}/NumberRoutes/{clientId}/DefaultRoutes";

        public static string GetEligibleCallerIdRouteNumbers(int clientId)
         => $"{ApiUrlBase}/NumberRoutes/{clientId}/CallerIdRoutes";

        public static string GetEligibleFirstUsers(int clientId, ListParameters param) =>
            $"{ApiUrlBase}/EligibleFirstUsers/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string BulkAssignCallerIdPool(int clientId, int callerIdPoolId) =>
            $"{ApiUrlBase}/AssignCallerIdPool/{clientId}/{callerIdPoolId}";

        public static string BulkAssignCallFlow(int clientId, int callFlowId) =>
            $"{ApiUrlBase}/AssignCallFlow/{clientId}/{callFlowId}";

        public static string CreateMultipleNumberRoutes(int clientId) => $"{ApiUrlBase}/{clientId}/CreateMultiple";
    }
}