using PbxHubApi.Models.PbxModels;

namespace PbxHubApi.Common.NumberRouteModels
{
    public class RootPhoneNumber
    {
        public PhoneNumber PhoneNumber { get; set; }
        public bool HasRoute { get; set; }
        public string ClientName { get; set; }
    }
}
