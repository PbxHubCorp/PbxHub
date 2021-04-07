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

    }
}
