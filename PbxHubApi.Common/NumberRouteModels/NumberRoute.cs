using PbxHubApi.Common.SharedModels;
using PbxHubApi.Common.UserModels;
using System;

namespace PbxHubApi.Common.NumberRouteModels
{
    public class NumberRoute
    {
        public NumberRoute()
        {
            UserFirst = new UserLite();
            Destination = new Destination();
        }

        public int NumberRouteId { get; set; }

        public long PhoneNumber { get; set; }

        public long? CallerId { get; set; }

        public Destination Destination { get; set; }

        public UserLite UserFirst { get; set; }

        public int? ClientId { get; set; }

        public DateTime? AssignDate { get; set; }

        public CallerIdPool CallerIdPool { get; set; }

        public DateTime? LastUsedInPoolDateTime { get; set; }

        public string Description { get; set; }

    }
}
