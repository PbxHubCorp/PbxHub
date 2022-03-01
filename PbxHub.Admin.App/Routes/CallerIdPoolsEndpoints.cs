namespace PbxHub.Admin.App.Routes
{
    public static class CallerIdPoolsEndpoints
    {
        private const string ApiUrlBase = @"/api/CallerIdPools";

        public static string Create(int clientId) =>
            $"{ApiUrlBase}/{clientId}";

        public static string Get(int poolId) =>
            $"{ApiUrlBase}/{poolId}";

        public static string Update(int poolId) =>
            $"{ApiUrlBase}/{poolId}";

        public static string Delete(int poolId) =>
            $"{ApiUrlBase}/{poolId}";

        public static string GetTypes() =>
            $"{ApiUrlBase}/CallerIdPoolTypes";
    }
}
