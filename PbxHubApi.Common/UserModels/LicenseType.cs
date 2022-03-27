using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Common.UserModels
{
    public class LicenseType
    {
        public int id { get; set; }
        public string Name { get; set; }

        public static LicenseType ToLicenseType(UserLicenseType u) =>
            new LicenseType
            {
                id = u.LicenseTypeId,
                Name = u.Description
            };
    }
}
