namespace PbxHubApi.Database.CallRecordingModels
{
    public class Channeltranscriptionapr
    {
        public long CdrId { get; set; }
        public int TimeStamp { get; set; }
        public bool Outgoing { get; set; }
        public float? Confidence { get; set; }
        public string TranscriptText { get; set; }
        public string Words { get; set; }
        public short? Cmonth { get; set; }
    }
}
