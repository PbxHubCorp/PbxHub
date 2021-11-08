using System;

namespace PbxHub.Common.StaticPeers
{
    public class StaticPeer
    {
        public int staticPeerId { get; set; }
        public Guid staticPeerKey { get; set; }
        public string staticPeerName { get; set; }
        public string address { get; set; }
        public int port { get; set; }
        public bool defaultRoute { get; set; }
        public int maxChannels { get; set; }
        public string bindServer { get; set; }
        public Guid defaultDialPlan { get; set; }
        public int ringTime { get; set; }
        public int rateDeckId { get; set; }
        public bool enabled { get; set; }
        public string providerPrefix { get; set; }

        public string defaultRouteValue
        {
            get
            {
                return defaultRoute.ToString();
            }
            set
            {
                defaultRoute = value == "True";
            }
        }

        public string enabledValue
        {
            get
            {
                return enabled.ToString();
            }
            set
            {
                enabled = value == "True";
            }
        }
    }
}
