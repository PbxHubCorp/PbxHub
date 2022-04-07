using PbxHubApi.Common.SharedModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHubApi.Common.UserModels
{
    public class CallForwarding
    {
        public CallForwarding ()
        {
            CallForwardingEnabled = false;
            Destination = new Destination(0, "None", DestinationTypes.Unassigned);
        }

        public bool CallForwardingEnabled { get; set; }
        public Destination Destination { get; set; }

    }
}
