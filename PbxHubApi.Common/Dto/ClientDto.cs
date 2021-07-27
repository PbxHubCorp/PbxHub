using PbxHubApi.Common.Databases.Microsoft.Pbx.Models;
using System;
using System.ComponentModel.DataAnnotations;

namespace PbxHubApi.Common.Dto
{
    public class ClientDto
    {
        public static ClientDto ClientDtoMap(Client _client) =>
            new ClientDto
            {
                ClientId = _client.ClientId,
                ClientName = _client.ClientName,
                CallStatusPostback = _client.CallStatusPostback ?? "n/a", //FIXTHIS : Put and post need to be asjusted as well
                MaxDialerCpr = _client.MaxDialerCpr,
                TimeBetweenEachDialerQueryInSeconds = _client.TimeBetweenEachDialerQueryInSeconds,
                Dialer = _client.DialerHandled,
                AdministratorEmail = _client.AdministratorEmail ?? "n/a",
                AgentStatusPostback = _client.AgentStatusPostback ?? "n/a",
                DedicatedPbx = _client.DedicatedPbx ?? "n/a",
                CallReportingHistory = _client.CallReportingHistory,
                CallRecordingHistory = _client.CallRecordingHistory,
                ParentClient = _client.ParentClient ?? 1,
                AdvancedUsers = _client.AdvancedUsers,
                MidLevelUsers = _client.MidLevelUsers,
                BasicLevelUsers = _client.BasicLevelUsers,
                Reporting = _client.Reporting,
                CallRecording = _client.CallRecording,
                Tts = _client.Tts,
                Sms = _client.Sms,
                KeyEnabled = _client.KeyEnabled,
            };

        /// <summary>
        /// Used to update an entity object with passed in values
        /// </summary>
        /// <param name="x">Values to update the Entity Obj</param>
        /// <param name="u">Entity Obj</param>
        /// <returns></returns>
        public static bool Merge(Client x, ref Client u)
        {
            if (u.ClientId != x.ClientId)
            {
                return false;
            }
            u.ClientId = u.ClientId == x.ClientId ? u.ClientId : x.ClientId;
            u.ClientName = u.ClientName == x.ClientName ? u.ClientName : x.ClientName;
            u.CallStatusPostback = u.CallStatusPostback == x.CallStatusPostback ? u.CallStatusPostback : x.CallStatusPostback;
            u.MaxDialerCpr = u.MaxDialerCpr == x.MaxDialerCpr ? u.MaxDialerCpr : x.MaxDialerCpr;
            u.TimeBetweenEachDialerQueryInSeconds = u.TimeBetweenEachDialerQueryInSeconds == x.TimeBetweenEachDialerQueryInSeconds ? u.TimeBetweenEachDialerQueryInSeconds : x.TimeBetweenEachDialerQueryInSeconds;
            u.DialerHandled = u.DialerHandled == x.DialerHandled ? u.DialerHandled : x.DialerHandled;
            u.AdministratorEmail = u.AdministratorEmail == x.AdministratorEmail ? u.AdministratorEmail : x.AdministratorEmail;
            u.AgentStatusPostback = u.AgentStatusPostback == x.AgentStatusPostback ? u.AgentStatusPostback : x.AgentStatusPostback;
            u.DedicatedPbx = u.DedicatedPbx == x.DedicatedPbx ? u.DedicatedPbx : x.DedicatedPbx;
            u.CallReportingHistory = u.CallReportingHistory == x.CallReportingHistory ? u.CallReportingHistory : x.CallReportingHistory;
            u.CallRecordingHistory = u.CallRecordingHistory == x.CallRecordingHistory ? u.CallRecordingHistory : x.CallRecordingHistory;
            u.ParentClient = u.ParentClient == x.ParentClient ? u.ParentClient : x.ParentClient;
            u.AdvancedUsers = u.AdvancedUsers == x.AdvancedUsers ? u.AdvancedUsers : x.AdvancedUsers;
            u.MidLevelUsers = x.MidLevelUsers;
            u.BasicLevelUsers = x.BasicLevelUsers;
            u.Reporting = u.Reporting == x.Reporting ? u.Reporting : x.Reporting;
            u.CallRecording = u.CallRecording == x.CallRecording ? u.CallRecording : u.CallRecording;
            u.Tts = u.Tts == x.Tts ? u.Tts : x.Tts;
            u.Sms = u.Sms == x.Sms ? u.Sms : x.Sms;
            u.KeyEnabled = u.KeyEnabled == x.KeyEnabled ? u.KeyEnabled : x.KeyEnabled;

            return true;
        }

        public static Client ClientMapDto(ClientDto _clientdto) =>
            new Client
            {
                ClientId = _clientdto.ClientId,
                ClientName = _clientdto.ClientName,
                CallStatusPostback = _clientdto.CallStatusPostback,
                MaxDialerCpr = _clientdto.MaxDialerCpr,
                TimeBetweenEachDialerQueryInSeconds = _clientdto.TimeBetweenEachDialerQueryInSeconds,
                DialerHandled = _clientdto.Dialer,
                AdministratorEmail = _clientdto.AdministratorEmail,
                AgentStatusPostback = _clientdto.AgentStatusPostback,
                DedicatedPbx = _clientdto.DedicatedPbx,
                CallReportingHistory = _clientdto.CallReportingHistory,
                CallRecordingHistory = _clientdto.CallRecordingHistory,
                ParentClient = _clientdto.ParentClient,
                AdvancedUsers = _clientdto.AdvancedUsers,
                MidLevelUsers = _clientdto.MidLevelUsers,
                BasicLevelUsers = _clientdto.BasicLevelUsers,
                Reporting = _clientdto.Reporting,
                CallRecording = _clientdto.CallRecording,
                Tts = _clientdto.Tts,
                Sms = _clientdto.Sms,
                KeyEnabled = _clientdto.KeyEnabled,
            };

        public int ClientId { get; set; }
        [Required]
        [StringLength(100)]
        public string ClientName { get; set; }
        public DateTime EntryDate { get; }
        public string CallStatusPostback { get; set; }
        public int? MaxDialerCpr { get; set; }
        public int? TimeBetweenEachDialerQueryInSeconds { get; set; }
        public bool? Dialer { get; set; }
        [StringLength(200)]
        public string AdministratorEmail { get; set; }
        [StringLength(200)]
        public string AgentStatusPostback { get; set; }
        [StringLength(200)]
        public string DedicatedPbx { get; set; }
        [Range(0, 365,
        ErrorMessage = "Value for {0} must be between {1} and {2}.")]
        public int CallReportingHistory { get; set; }
        [Range(0, 365,
        ErrorMessage = "Value for {0} must be between {1} and {2}.")]
        public int CallRecordingHistory { get; set; }
        public int? ParentClient { get; set; }
        public int AdvancedUsers { get; set; }
        public int MidLevelUsers { get; set; }
        public int BasicLevelUsers { get; set; }
        [Required]
        public bool? Reporting { get; set; }
        [Required]
        public bool? CallRecording { get; set; }
        [Required]
        public bool? Tts { get; set; }
        [Required]
        public bool? Sms { get; set; }
        [Required]
        public bool? KeyEnabled { get; set; }


    }




}
