namespace PbxHub.Common
{
    public enum PermissionLevel
    {
        Administrator = 1,
        CustomerService = 2,
        CustomerAdmin = 3,
        User = 4
    }

    public class AuthLevel
    {
        public int authLevel1 { get; set; }
        public string description { get; set; }
    }
}
