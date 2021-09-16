using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Common.UserModels
{
    public class UserLite
    {
        public int id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public static UserLite ToDto(PhoneUser p) =>
            new UserLite
            {
                id = p.UserId,
                FirstName = p.FirstName,
                LastName = p.LastName
            };
    }
}
