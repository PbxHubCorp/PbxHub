using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Common.UserModels
{
    public class UserLite
    {
        public int id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PortalEmail { get; set; }
        public string ClientName { get; set; }
        public int ClientId { get; set; }

        public static UserLite ToDto(PhoneUser p) =>
            new UserLite
            {
                id = p.UserId,
                FirstName = p.FirstName,
                LastName = p.LastName,
                ClientId = p.ClientId.Value,
            };
    }
}
