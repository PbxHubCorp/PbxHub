using System;

namespace PbxHubApi.Database.CallRecordingModels
{
    public class ChannelRecording
    {
        public long CdrId { get; set; }
        public DateTime? EntryDate { get; set; }
        public int? TimestampStart { get; set; }
        public int? TimestampEnd { get; set; }
    }
}
