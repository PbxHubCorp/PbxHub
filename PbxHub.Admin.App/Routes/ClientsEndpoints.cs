namespace PbxHub.Admin.App.Routes
{
    public static class ClientsEndpoints
    {
        public const string ClientsApiUrlBase = @"/api/Clients";
        public static string GetList() => $"{ClientsApiUrlBase}";
        public static string GetList(int clientId) => $"{ClientsApiUrlBase}/Clients/{clientId}";
        public static string Create() => $"{ClientsApiUrlBase}/";
        public static string Get(int clientId) => $"{ClientsApiUrlBase}/{clientId}";
        public static string GetUsers(int clientId) => $"{ClientsApiUrlBase}/Users/{clientId}";
        public static string GetCallerIdPools(int clientId) => $"{ClientsApiUrlBase}/CallerIdPools/{clientId}";
    }
}
