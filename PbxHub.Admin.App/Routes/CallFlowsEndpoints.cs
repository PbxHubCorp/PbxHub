namespace PbxHub.Admin.App.Routes
{
    public static class CallFlowsEndpoints
    {
        private const string CallFlowsApiUrlBase = @"/api/CallFlows";

        private const string ExtensionsApiUrlBase = @"/api/CallFlows/Extensions";

        private const string StepsApiUrlBase = @"/api/CallFlows/Steps";

        public static string Create(int clientId) =>
            $"{CallFlowsApiUrlBase}/{clientId}";

        public static string Get(int callFlowId) =>
            $"{CallFlowsApiUrlBase}/{callFlowId}";

        public static string Update(int callFlowId) =>
            $"{CallFlowsApiUrlBase}/{callFlowId}";

        public static string Delete(int callFlowId) =>
            $"{CallFlowsApiUrlBase}/{callFlowId}";

        public static string CreateExtension(int callFlowId) =>
            $"{ExtensionsApiUrlBase}/{callFlowId}";

        public static string UpdateExtensions(int callFlowId) =>
            $"{ExtensionsApiUrlBase}/{callFlowId}";

        public static string DeleteExtension(int callFlowId, string extensionName) =>
            $"{ExtensionsApiUrlBase}/{callFlowId}/{extensionName}";

        public static string CreateStep(int callFlowId) =>
            $"{StepsApiUrlBase}/{callFlowId}";

        public static string UpdateStep(int callFlowId) =>
            $"{StepsApiUrlBase}/{callFlowId}";

        public static string DeleteStep(int callFlowId, int stepId) =>
            $"{StepsApiUrlBase}/{callFlowId}/{stepId}";

        public static string GetTemplate(int clientId) =>
            $"{CallFlowsApiUrlBase}/Template/{clientId}";

        public static string GetDestinationTypes() =>
            $"{CallFlowsApiUrlBase}/DestinationTypes";
    }
}
