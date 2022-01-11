namespace PbxHub.Common.Users
{
    public class UserLite
    {
        public int id { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string portalEmail { get; set; }
        public int clientId { get; set; }
        public string clientName { get; set; }
        public string fullName => firstName + " " + lastName;
    }
}