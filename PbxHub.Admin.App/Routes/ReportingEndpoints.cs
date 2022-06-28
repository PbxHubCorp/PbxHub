namespace PbxHub.Admin.App.Routes
{
    #region Report
    
    public static class ReportsEndpoints
    {
        private const string ApiUrlBase = @"/api/Reports";

        public static string Create(int clientId) =>
            $"{ApiUrlBase}/{clientId}";

        public static string Get(int reportId) =>
            $"{ApiUrlBase}/{reportId}";

        public static string Update(int reportId) =>
            $"{ApiUrlBase}/{reportId}";

        public static string Delete(int reportId) =>
            $"{ApiUrlBase}/{reportId}";

        public static string GetReportFiles => $"{ApiUrlBase}/getReportFiles";

        public static string Download => $"{ApiUrlBase}/download";
        public static string TriggerReport => $"{ApiUrlBase}/trigger";
        public static string GetEmailUserIds => $"{ApiUrlBase}/emailRecipients";
    }
    
    #endregion

    #region ReportFilter

    public static class FiltersEndpoints
    {
        private const string ApiUrlBase = @"/api/Filters";

        public static string Create(int clientId) =>
            $"{ApiUrlBase}/{clientId}";

        public static string Get(int filterId) =>
            $"{ApiUrlBase}/{filterId}";

        public static string Delete(int filterId) =>
            $"{ApiUrlBase}/{filterId}";
    }

    #endregion

    #region CallStateFilter

    public static class CallStateFiltersEndpoints
    {
        private const string ApiUrlBase = @"/api/CallStateFilters";

        public static string Create(int clientId) =>
            $"{ApiUrlBase}/{clientId}";

        public static string Get(int stateId) =>
            $"{ApiUrlBase}/{stateId}";

        public static string Update(int stateId) =>
            $"{ApiUrlBase}/{stateId}";

        public static string Delete(int stateId) =>
            $"{ApiUrlBase}/{stateId}";
    }

    #endregion

    #region UserStateFilter

    public static class UserStateFiltersEndpoints
    {
        private const string ApiUrlBase = @"/api/UserStateFilters";

        public static string Create(int clientId) =>
            $"{ApiUrlBase}/{clientId}";

        public static string Get(int stateId) =>
            $"{ApiUrlBase}/{stateId}";

        public static string Update(int stateId) =>
            $"{ApiUrlBase}/{stateId}";

        public static string Delete(int stateId) =>
            $"{ApiUrlBase}/{stateId}";
    }

    #endregion
}