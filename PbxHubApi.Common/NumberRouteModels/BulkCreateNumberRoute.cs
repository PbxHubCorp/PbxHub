using System;
using System.Collections.Generic;
using PbxHubApi.Common.SharedModels;
using PbxHubApi.Common.UserModels;

namespace PbxHubApi.Common.NumberRouteModels
{
    public class BulkCreateNumberRoute
    {
        public BulkCreateNumberRoute()
        {
            UserFirst = new UserLite();
            Destination = new Destination();
        }

        public int NumberRouteId { get; set; }
        public List<long> PhoneNumbers { get; set; }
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