using PbxHub.Common.Shared;

namespace PbxHub.Admin.App.Routes
{
    public static class AutoAttendantsEndpoints
    {
        private const string AutoAttendantsApiUrlBase = @"/api/AutoAttendants";

        public static string Create(int clientId) =>
            $"{AutoAttendantsApiUrlBase}/{clientId}";

        public static string Get(int autoAttendantId) =>
            $"{AutoAttendantsApiUrlBase}/{autoAttendantId}";

        public static string GetTemplate(int clientId) =>
            $"{AutoAttendantsApiUrlBase}/Template/{clientId}";

        public static string AssignSound(int autoAttendantId, GreetingType type) =>
            $"{AutoAttendantsApiUrlBase}/AssignSound/{autoAttendantId}?type={type}";

        public static string GetDigitRoutes(int autoAttendantId, ListParameters param) =>
            $"{AutoAttendantsApiUrlBase}/DigitRoutes/{autoAttendantId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string GetTemplateDigitRoutes(ListParameters param) =>
            $"{AutoAttendantsApiUrlBase}/TemplateDigitRoutes" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string UpdateDigitRoutes(int autoAttendantId) =>
            $"{AutoAttendantsApiUrlBase}/UpdateDigitRoutes/{autoAttendantId}";
    }
}
