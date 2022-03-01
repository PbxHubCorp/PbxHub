namespace PbxHub.Admin.App.Routes
{
    public static class NumberRoutesEndpoints
    {
        public const string ApiUrlBase = @"/api/NumberRoutes";
        public static string BulkAssignCallerIdPool(int clientId, int callerIdPoolId) => $"{ApiUrlBase}/AssignCallerIdPool/{clientId}/{callerIdPoolId}";
        public static string BulkAssignCallFlow(int clientId, int callFlowId) => $"{ApiUrlBase}/AssignCallFlow/{clientId}/{callFlowId}";

        public static string CreateMultipleNumberRoutes(int clientId) => $"{ApiUrlBase}/{clientId}/CreateMultiple";
    }
}