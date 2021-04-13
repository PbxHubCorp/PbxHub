using System.ComponentModel.DataAnnotations;
using PbxHub.Common;

namespace PbxHub.Admin.App.Models
{
    public class EditClient
    {
        [Required]
        public int clientId { get; set; }
        [Required]
        public string clientName { get; set; }
        [Required]
        public string administratorEmail { get; set; }
        [Required]
        public string dedicatedPbx { get; set; }
        [Required]
        public int callReportingHistory { get; set; }
        [Required]
        public bool callRecording { get; set; }
        [Required]
        public bool keyEnabled { get; set; }
        [Required]
        public string entryDate { get; set; }
        [Required]
        public string callStatusPostback { get; set; }
        [Required]
        public int maxDialerCpr { get; set; }
        [Required]
        public int timeBetweenEachDialerQueryInSeconds { get; set; }
        [Required]
        public bool dialer { get; set; }
        [Required]
        public string agentStatusPostback { get; set; }
        [Required]
        public int callRecordingHistory { get; set; }
        [Required]
        public int parentClient { get; set; }
        [Required]
        public int advancedUsers { get; set; }
        [Required]
        public int midLevelUsers { get; set; }
        [Required]
        public int basicLevelUsers { get; set; }
        [Required]
        public bool reporting { get; set; }
        [Required]
        public bool tts { get; set; }
        [Required]
        public bool sms { get; set; }



        public EditClient() { }

        public EditClient(Client client)
        {
            clientId = client.clientId;
            clientName = client.clientName;
            administratorEmail = client.administratorEmail;
            dedicatedPbx = ((client.dedicatedPbx == null) ? "" : client.dedicatedPbx);
            callReportingHistory = client.callReportingHistory;
            callRecording = client.callRecording;
            keyEnabled = client.keyEnabled;
            entryDate = client.entryDate;
            callStatusPostback = ((client.callStatusPostback == null) ? "" : client.callStatusPostback);
            maxDialerCpr = client.maxDialerCpr;
            timeBetweenEachDialerQueryInSeconds = client.timeBetweenEachDialerQueryInSeconds;
            dialer = client.dialer;
            agentStatusPostback = ((client.agentStatusPostback == null) ? "" : client.agentStatusPostback);
            callRecordingHistory = client.callRecordingHistory;
            parentClient = ((client.parentClient == null) ? 0 : client.parentClient);
            advancedUsers = client.advancedUsers;
            midLevelUsers = client.midLevelUsers;
            basicLevelUsers = client.basicLevelUsers;
            reporting = client.reporting;
            tts = client.tts;
            sms = client.sms;
        }
    }
}
