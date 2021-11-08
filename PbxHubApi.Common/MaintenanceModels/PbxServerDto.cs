using System;
using PbxHubApi.Common.DtoHelpers;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Common.MaintenanceModels
{
    public class PbxServerDto
    {
        public int id { get; set; }
        public string PbxIp { get; set; }
        public string HostName { get; set; }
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

        public static PbxServerDto ToDto(PbxSetting pbxSetting) =>
            new PbxServerDto
            {
                id = pbxSetting.PbxIp,
                PbxIp = IPConvertHelper.IntToIPString(pbxSetting.PbxIp),
                HostName = pbxSetting.PbxmachineName,
                Active = pbxSetting.Active,
                AllowRegistrations = pbxSetting.AllowRegistrations,
                MaxSessions = pbxSetting.MaxSessions,
                PreferredStaticPeer = pbxSetting.PreferredStaticPeer,
                Cdrserver = pbxSetting.Cdrserver,
                AllowOutboundDialPlan = pbxSetting.AllowOutboundDialPlan,
                LastStartDateTime = pbxSetting.LastStartDateTime,
                MaxDialerSessions = pbxSetting.MaxDialerSessions,
                RecHeartBeatServer = pbxSetting.RecHeartBeatServer,
                LogServer = pbxSetting.LogServer
            };

        public static PbxSetting FromDto(PbxServerDto p) =>
            new PbxSetting
            {
                PbxmachineName = p.HostName,
                PbxIp = IPConvertHelper.IPStringToInt(p.PbxIp),
                Active = p.Active,
                AllowRegistrations = p.AllowRegistrations,
                MaxSessions = p.MaxSessions,
                PreferredStaticPeer = p.PreferredStaticPeer,
                Cdrserver = p.Cdrserver,
                AllowOutboundDialPlan = p.AllowOutboundDialPlan,
                LastStartDateTime = p.LastStartDateTime,
                MaxDialerSessions = p.MaxDialerSessions,
                RecHeartBeatServer = p.RecHeartBeatServer,
                LogServer = p.LogServer
            };

        public static void Merge(PbxServerDto p, ref PbxSetting s)
        {
            s.PbxmachineName = p.HostName;
            s.PbxIp = IPConvertHelper.IPStringToInt(p.PbxIp);
            s.Active = p.Active;
            s.AllowRegistrations = p.AllowRegistrations;
            s.MaxSessions = p.MaxSessions;
            s.PreferredStaticPeer = p.PreferredStaticPeer;
            s.Cdrserver = p.Cdrserver;
            s.AllowOutboundDialPlan = p.AllowOutboundDialPlan;
            s.LastStartDateTime = p.LastStartDateTime;
            s.MaxDialerSessions = p.MaxDialerSessions;
            s.RecHeartBeatServer = p.RecHeartBeatServer;
            s.LogServer = p.LogServer;
        }
    }
}
