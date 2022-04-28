using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.App.Routes
{
    public static class AutoAttendantsEndpoints
    {
        private const string ApiUrlBase = @"/api/AutoAttendants";

        public static string Create(int clientId) =>
            $"{ApiUrlBase}/{clientId}";

        public static string Get(int autoAttendantId) =>
            $"{ApiUrlBase}/{autoAttendantId}";

        public static string Update(int autoAttendantId) =>
            $"{ApiUrlBase}/{autoAttendantId}";

        public static string Delete(int autoAttendantId) =>
            $"{ApiUrlBase}/{autoAttendantId}";

        public static string GetTemplate(int clientId) =>
            $"{ApiUrlBase}/Template/{clientId}";

        public static string AssignSound(int autoAttendantId, GreetingType type) =>
            $"{ApiUrlBase}/AssignSound/{autoAttendantId}?type={type}";

        public static string GetDigitRoutes(int autoAttendantId, ListParameters param) =>
            $"{ApiUrlBase}/DigitRoutes/{autoAttendantId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchText}";

        public static string GetDigitRoutes(int autoAttendantId) =>
            $"{ApiUrlBase}/DigitRoutes/{autoAttendantId}";

        public static string GetTemplateDigitRoutes(ListParameters param) =>
            $"{ApiUrlBase}/TemplateDigitRoutes" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchText}";

        public static string GetTemplateDigitRoutes() =>
            $"{ApiUrlBase}/TemplateDigitRoutes";

        public static string UpdateDigitRoutes(int autoAttendantId) =>
            $"{ApiUrlBase}/UpdateDigitRoutes/{autoAttendantId}";
    }
}
