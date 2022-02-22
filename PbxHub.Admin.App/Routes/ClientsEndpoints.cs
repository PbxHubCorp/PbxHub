using PbxHub.Common.Shared;

namespace PbxHub.Admin.App.Routes
{
    public static class ClientsEndpoints
    {
        private const string ClientsApiUrlBase = @"/api/Clients";

        public static string GetList(ListParameters param) =>
            $"{ClientsApiUrlBase}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string GetList(int clientId, ListParameters param) =>
            $"{ClientsApiUrlBase}/Clients/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string Create() =>
            $"{ClientsApiUrlBase}/";

        public static string Get(int clientId) =>
            $"{ClientsApiUrlBase}/{clientId}";

        public static string GetPermission(string email, string password) =>
            $"{ClientsApiUrlBase}/Permission?Email={email}&Password={password}";

        public static string GetAutoAttendants(int clientId, ListParameters param) =>
            $"{ClientsApiUrlBase}/AutoAttendants/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string GetBlockNumbers(int clientId, ListParameters param) =>
            $"{ClientsApiUrlBase}/BlockNumbers/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string GetCallerIdPools(int clientId, ListParameters param) =>
            $"{ClientsApiUrlBase}/CallerIdPools/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string GetCallFlows(int clientId, ListParameters param) =>
            $"{ClientsApiUrlBase}/CallFlows/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string GetNumberRoutes(int clientId, ListParameters param) =>
            $"{ClientsApiUrlBase}/NumberRoutes/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string GetQueues(int clientId, ListParameters param) =>
            $"{ClientsApiUrlBase}/Queues/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string GetUsers(int clientId, ListParameters param) =>
            $"{ClientsApiUrlBase}/Users/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string GetSoundFiles(int clientId, ListParameters param) =>
            $"{ClientsApiUrlBase}/SoundFiles/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string GetReports(int clientId, ListParameters param) =>
            $"{ClientsApiUrlBase}/Reports/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string GetReportFilters(int clientId, ListParameters param) =>
            $"{ClientsApiUrlBase}/ReportFilters/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string GetVoicemailUsers(int clientId) =>
            $"{ClientsApiUrlBase}/VoicemailUsers/{clientId}";

        public static string GetDestinationTypes() =>
            $"{ClientsApiUrlBase}/DestinationTypes";

        public static string GetPbxTimeZones(ListParameters param) =>
            $"{ClientsApiUrlBase}/PbxTimeZones" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";        
    }
}
