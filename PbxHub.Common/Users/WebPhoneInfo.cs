namespace PbxHub.Common.Users
{
    public class WebPhoneInfo
    {
        public string sipUserName { get; set; }
        public string sipPassword { get; set; }
        public string sipServer { get; set; }
        public string sipPort { get; set; }
        public string userAgent { get; set; }
        public string phoneApi { get; set; }
        public bool allowRegistration { get; set; }
        public string registeredIp { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public int extension { get; set; }
        public int userId { get; set; }
        public string clientId { get; set; }
    }
}