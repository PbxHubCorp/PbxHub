namespace PbxHub.Common.Users
{
    public class UserLite
    {
        public int id { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }

        public string fullName => firstName + " " + lastName;
    }
}