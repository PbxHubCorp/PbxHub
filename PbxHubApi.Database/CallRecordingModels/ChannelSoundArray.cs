namespace PbxHubApi.Database.CallRecordingModels
{
    public class ChannelSoundArray
    {
        public long? CdrId { get; set; }
        public int? TimeStamp { get; set; }
        public bool Outgoing { get; set; }
        public bool Sensitive { get; set; }
        public short? ChannelState { get; set; }
        public byte[] SoundArray { get; set; }
        public short? ClientId { get; set; }
        public short? Cmonth { get; set; }
    }
}
