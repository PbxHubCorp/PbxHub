using PbxHubApi.Database.PbxModels;
using System;

namespace PbxHubApi.Common.ServerModels
{
    public class Server
    {
        public int id { get; set; }
        public string PbxIp { get; set; }
        public string PbxmachineName { get; set; }
        public bool Active { get; set; }
        public bool AllowRegistrations { get; set; }
        public short MaxSessions { get; set; }
        public Guid PreferredStaticPeer { get; set; }
        public string Cdrserver { get; set; }
        public bool AllowOutboundDialPlan { get; set; }
        public DateTime? LastStartDateTime { get; set; }
        public short MaxDialerSessions { get; set; }
        public bool RecHeartBeatServer { get; set; }
        public string LogServer { get; set; }
    }
}
