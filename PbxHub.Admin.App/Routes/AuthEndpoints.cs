namespace PbxHub.Admin.App.Routes
{
    public static class AuthEndpoints
    {
        public const string AuthApiUrlBase = @"/api/Auth";

        public static string Login() =>
            $"{AuthApiUrlBase}/Login";

        public static string RefreshToken() =>
            $"{AuthApiUrlBase}/RefreshToken";

        public static string ChangeTheme(int userId, bool dark) =>
            $"{AuthApiUrlBase}/ChangeTheme/{userId}?darkMode={dark}";

        public static string ChangePasswordUser() =>
            $"{AuthApiUrlBase}/ChangePasswordUser";

        public static string SetUserPassword(int userId) =>
            $"{AuthApiUrlBase}/SetUserPassword/{userId}";

        public static string GetAuthLevels() =>
            $"{AuthApiUrlBase}/AuthLevels";
    }
}
