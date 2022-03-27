namespace PbxHub.Admin.App.Routes
{
    public static class SoundFilesEndpoints
    {
        private const string ApiUrlBase = @"/api/SoundFiles";

        public static string Upload(int clientId) =>
            $"{ApiUrlBase}/Upload/{clientId}";

        public static string Get(int id) =>
            $"{ApiUrlBase}/{id}";

        public static string GetData(string soundId) =>
            $"{ApiUrlBase}/SoundData/{soundId}";

        public static string Delete(string soundId) =>
            $"{ApiUrlBase}/{soundId}";

        public static string Download(string soundId) =>
            $"{ApiUrlBase}/Download/{soundId}";
    }
}
