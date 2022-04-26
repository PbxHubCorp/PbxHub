using PbxHub.Shared;

namespace PbxHub.Admin.App.Routes
{
    public static class ClientsEndpoints
    {
        private const string ApiUrlBase = @"/api/Clients";

        public static string GetList(ListParameters param) =>
            $"{ApiUrlBase}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchText}";

        public static string GetList(int clientId, ListParameters param) =>
            $"{ApiUrlBase}/Clients/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchText}";

        public static string Create() =>
            $"{ApiUrlBase}/";

        public static string Get(int clientId) =>
            $"{ApiUrlBase}/{clientId}";

        public static string Update(int clientId) =>
            $"{ApiUrlBase}/{clientId}";

        public static string Delete(int clientId) =>
            $"{ApiUrlBase}/{clientId}";

        public static string GetPermission(string email, string password) =>
            $"{ApiUrlBase}/Permission?Email={email}&Password={password}";

        public static string GetAutoAttendants(int clientId, ListParameters param) =>
            $"{ApiUrlBase}/AutoAttendants/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchText}";

        public static string GetBlockNumbers(int clientId, ListParameters param) =>
            $"{ApiUrlBase}/BlockNumbers/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchText}";

        public static string GetCallerIdPools(int clientId, ListParameters param) =>
            $"{ApiUrlBase}/CallerIdPools/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchText}";

        public static string GetCallFlows(int clientId, ListParameters param) =>
            $"{ApiUrlBase}/CallFlows/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchText}";

        public static string GetNumberRoutes(int clientId, ListParameters param) =>
            $"{ApiUrlBase}/NumberRoutes/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchText}";

        public static string GetQueues(int clientId, ListParameters param) =>
            $"{ApiUrlBase}/Queues/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchText}";

        public static string GetUsers(int clientId, ListParameters param) =>
            $"{ApiUrlBase}/Users/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchText}";

        public static string GetSoundFiles(int clientId, ListParameters param) =>
            $"{ApiUrlBase}/SoundFiles/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchText}";

        public static string GetReports(int clientId, ListParameters param) =>
            $"{ApiUrlBase}/Reports/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchText}";

        public static string GetReportFilters(int clientId, ListParameters param) =>
            $"{ApiUrlBase}/ReportFilters/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchText}";

        public static string GetVoicemailUsers(int clientId) =>
            $"{ApiUrlBase}/VoicemailUsers/{clientId}";

        public static string GetDestinationTypes() =>
            $"{ApiUrlBase}/DestinationTypes";

        public static string GetPbxTimeZones(ListParameters param)
        {
            return param is null
                ? $"{ApiUrlBase}/PbxTimeZones"
                : $"{ApiUrlBase}/PbxTimeZones" + $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchText}";
        }

        public static string CheckForTts(int clientId) =>
            $"{ApiUrlBase}/CheckForTts/{clientId}";
    }
}
