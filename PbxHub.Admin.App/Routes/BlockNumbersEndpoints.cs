namespace PbxHub.Admin.App.Routes
{
    public static class BlockNumbersEndpoints
    {
        private const string BlockNumbersApiUrlBase = @"/api/BlockNumbers";

        public static string Create(int clientId) =>
            $"{BlockNumbersApiUrlBase}/{clientId}";

        public static string Get(int blockNumberId) =>
            $"{BlockNumbersApiUrlBase}/{blockNumberId}";
    }
}
