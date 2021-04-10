namespace PbxHub.Admin.App.Models
{
    public class Client
    {
        public int clientId { get; set; }
        public string clientName { get; set; }
        public string administratorEmail { get; set; }
        public string dedicatedPbx { get; set; }
        public int callReportingHistory { get; set; }
        public bool callRecording { get; set; }
        public bool keyEnabled { get; set; }
        public string entryDate { get; set; }
        public string callStatusPostback { get; set; }
        public int maxDialerCpr { get; set; }
        public int timeBetweenEachDialerQueryInSeconds { get; set; }
        public bool dialer { get; set; }
        public string agentStatusPostback { get; set; }
        public int callRecordingHistory { get; set; }
        public int parentClient { get; set; }
        public int advancedUsers { get; set; }
        public int midLevelUsers { get; set; }
        public int basicLevelUsers { get; set; }
        public bool reporting { get; set; }
        public bool tts { get; set; }
        public bool sms { get; set; }
    }
}
