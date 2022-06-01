using PbxHub.Shared;

namespace PbxHub.Admin.App.Routes
{
    public static class VoiceMailsEndpoints
    {
        private const string ApiUrlBase = @"/api/VoiceMails";

        public static string GetVoiceMails(int userId, ListParameters param) =>
            $"{ApiUrlBase}/{userId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}";
    }
}
