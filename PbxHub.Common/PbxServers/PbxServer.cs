using System;

namespace PbxHub.Common.PbxServers
{
    public class PbxServer
    {
        public int id { get; set; }
        public string pbxIp { get; set; }
        public string hostName { get; set; }
        public bool active { get; set; }
        public bool allowRegistrations { get; set; }
        public short maxSessions { get; set; }
        public Guid preferredStaticPeer { get; set; }
        public string cdrserver { get; set; }
        public bool allowOutboundDialPlan { get; set; }
        public DateTime? lastStartDateTime { get; set; }
        public short maxDialerSessions { get; set; }
        public bool recHeartBeatServer { get; set; }
        public string logServer { get; set; }
    }
}
