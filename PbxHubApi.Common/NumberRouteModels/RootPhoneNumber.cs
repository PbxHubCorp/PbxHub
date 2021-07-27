using PbxHubApi.Common.Databases.Microsoft.Pbx.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PbxHubApi.Common.NumberRouteModels
{
    public class RootPhoneNumber
    {
        public PhoneNumber PhoneNumber { get; set; }

        public bool HasRoute { get; set; }

        public string ClientName { get; set; }
    }
}
