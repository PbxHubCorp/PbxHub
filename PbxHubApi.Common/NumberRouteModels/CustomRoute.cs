using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHubApi.Common.NumberRouteModels
{
    public class CustomRoute
    {
        public Guid UserKey { get; set; }
        public Guid ClientKey { get; set; }
        public PhoneNumberDto PhoneNumber { get; set; }
        public Guid DialPlanKey { get; set; }
    }
}
