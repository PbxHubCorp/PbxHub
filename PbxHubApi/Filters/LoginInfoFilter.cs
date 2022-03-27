namespace PbxHubApi.Filters
{
    public class LoginInfoFilter
    {
        public string Email { get; set; }
        public string Password { get; set; }

        public LoginInfoFilter()
        {
            Email = null;
            Password = null;
        }

        public LoginInfoFilter(string email, string password)
        {
            Email = email;
            Password = password;
        }
    }
}
