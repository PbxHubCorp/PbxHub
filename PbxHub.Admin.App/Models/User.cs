namespace PbxHub.Admin.App.Models
{
    public class User
    {
        public int userId { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string email { get; set; }
        public int authLevel { get; set; }
        public string authToken { get; set; }
        public string authExpire { get; set; }
        public int currentClient { get; set; }

    }
}
