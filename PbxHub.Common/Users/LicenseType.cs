namespace PbxHub.Common.Users
{
    public enum LicenseLevel
    {
        TopLevel,
        MidLevel,
        LowLevel
    }

    public class LicenseType
    {
        public int id { get; set; }
        public string name { get; set; }
    }
}