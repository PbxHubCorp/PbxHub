using PbxHub.Common.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHub.Common.Users
{
    public class CallForwarding
    {
        public CallForwarding()
        {
            CallForwardingEnabled = false;
            Destination = new Destination();
            Destination.type = new DestinationType();
        }

        public bool CallForwardingEnabled { get; set; }
        public Destination Destination { get; set; }
    }
}
