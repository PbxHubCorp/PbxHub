namespace PbxHub.Admin.App.Routes
{
    public static class CallerIdPoolsEndpoints
    {
        private const string CallerIdPoolsApiUrlBase = @"/api/CallerIdPools";

        public static string Create(int clientId) =>
            $"{CallerIdPoolsApiUrlBase}/{clientId}";

        public static string Get(int poolId) =>
            $"{CallerIdPoolsApiUrlBase}/{poolId}";

        public static string GetTypes() =>
            $"{CallerIdPoolsApiUrlBase}/CallerIdPoolTypes";
    }
}
