using System;
using PbxHub.Common.VoiceMails;
using PbxHub.Shared;

namespace PbxHub.Admin.App.Routes
{
    public static class VoiceMailsEndpoints
    {
        private const string ApiUrlBase = @"/api/VoiceMails";

        public static string GetVoiceMails(int userId, VoiceMailListParameters param) =>
            $"{ApiUrlBase}/{userId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}+ " +
            $"&SearchText={param.SearchTerm}" +
            $"&ShowArchived={param.ShowArchived}";

        public static string ToggleArchiveVoiceMail(Guid SoundKey) =>
            $"{ApiUrlBase}/ToggleArchive/{SoundKey}";

        public static string GetSoundData(Guid soundKey) =>
            $"{ApiUrlBase}/GetSoundData/{soundKey}";

        public static string MarkAsPlayed(Guid soundKey) =>
            $"{ApiUrlBase}/MarkAsPlayed/{soundKey}";
    }
}
