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
            Enabled = false;
            Destination = new Destination()
            {
                id = 0,
                name = "None",
                type = new DestinationType()
                {
                    id = 0,
                    name = "unassigned"
                }
            };
        }

        public bool Enabled { get; set; }
        public Destination Destination { get; set; }
    }
}

