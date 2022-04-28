using System;

namespace PbxHubApi.Database.CallRecordingModels
{
    public class MonitorInfo
    {
        public MonitorInfo(string diskLocation, DateTime callStart, string iPAddress, bool available, int? clientId, Guid channelId, int cdrId)
        {
            DiskLocation = diskLocation;
            CallStart = callStart;
            IPAddress = iPAddress;
            Available = available;
            ClientId = clientId;
            ChannelId = channelId;
            CdrId = cdrId;
        }

        public string DiskLocation { get; set; }
        public DateTime CallStart { get; set; }
        public string IPAddress { get; set; }
        public bool Available { get; set; }
        public int? ClientId { get; set; }
        public Guid ChannelId { get; set; }
        public int CdrId { get; set; }
    }
}
