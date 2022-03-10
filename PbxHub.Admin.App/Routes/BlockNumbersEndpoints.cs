namespace PbxHub.Admin.App.Routes
{
    public static class BlockNumbersEndpoints
    {
        private const string ApiUrlBase = @"/api/BlockNumbers";

        public static string Create(int clientId) =>
            $"{ApiUrlBase}/{clientId}";

        public static string Get(int blockNumberId) =>
            $"{ApiUrlBase}/{blockNumberId}";

        public static string Update(int blockNumberId) =>
            $"{ApiUrlBase}/{blockNumberId}";

        public static string Delete(int blockNumberId) =>
            $"{ApiUrlBase}/{blockNumberId}";
    }
}
