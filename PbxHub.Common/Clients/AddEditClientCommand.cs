using FluentValidation;
using PbxHub.Common.Shared.Validation;

namespace PbxHub.Common.Clients
{
    public class AddEditClientCommand
    {
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public string EntryDate { get; set; }
        public string CallStatusPostback { get; set; }
        public int MaxDialerCpr { get; set; }
        public int TimeBetweenEachDialerQueryInSeconds { get; set; }
        public bool Dialer { get; set; }
        public string AdministratorEmail { get; set; }
        public string AgentStatusPostback { get; set; }
        public string DedicatedPbx { get; set; }
        public int CallReportingHistory { get; set; }
        public int CallRecordingHistory { get; set; }
        public int ParentClient { get; set; }
        public int AdvancedUsers { get; set; }
        public int MidLevelUsers { get; set; }
        public int BasicLevelUsers { get; set; }
        public bool Reporting { get; set; }
        public bool CallRecording { get; set; }
        public bool Tts { get; set; }
        public bool Sms { get; set; }
        public bool KeyEnabled { get; set; }

        public static AddEditClientCommand FromClient(Client client) =>
            new AddEditClientCommand
            {
                ClientId = client.clientId,
                ClientName = client.clientName,
                EntryDate = client.entryDate,
                CallStatusPostback = client.callStatusPostback,
                MaxDialerCpr = client.maxDialerCpr,
                TimeBetweenEachDialerQueryInSeconds = client.timeBetweenEachDialerQueryInSeconds,
                Dialer = client.dialer,
                AdministratorEmail = client.administratorEmail,
                AgentStatusPostback = client.agentStatusPostback,
                DedicatedPbx = client.dedicatedPbx,
                CallReportingHistory = client.callReportingHistory,
                CallRecordingHistory = client.callRecordingHistory,
                ParentClient = client.parentClient,
                AdvancedUsers = client.advancedUsers,
                MidLevelUsers = client.midLevelUsers,
                BasicLevelUsers = client.basicLevelUsers,
                Reporting = client.reporting,
                CallRecording = client.callRecording,
                Tts = client.tts,
                Sms = client.sms,
                KeyEnabled = client.keyEnabled,
            };
    }

    public class AddEditClientValidator : BaseValidator<AddEditClientCommand>
    {
        public AddEditClientValidator()
        {
            RuleFor(x => x.ClientId)
                .NotEmpty();

            RuleFor(x => x.ClientName)
                .NotEmpty()
                .Length(0, 100);

            RuleFor(x => x.CallReportingHistory)
                .InclusiveBetween(0, 365);

            RuleFor(x => x.CallRecordingHistory)
                .InclusiveBetween(0, 365);

            RuleFor(x => x.Reporting)
                .NotEmpty();

            RuleFor(x => x.CallRecording)
                .NotEmpty();

            RuleFor(x => x.Tts)
                .NotEmpty();

            RuleFor(x => x.Sms)
                .NotEmpty();

            RuleFor(x => x.KeyEnabled)
                .NotEmpty();
        }
    }
}
