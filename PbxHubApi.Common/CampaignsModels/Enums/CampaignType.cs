using System.ComponentModel;

namespace PbxHubApi.Common.CampaignsModels.Enums
{
    public enum CampaignType
    {
        [Description("None")] None,

        [Description("Pass all calls to the Agent")]
        PassAllCallsToTheAgent,

        [Description("Machine Detection Hangup on machine")]
        MachineDetectionHangupOnMachine,

        [Description("Machine Detection Leave automated message")]
        MachineDetectionLeaveAutomatedMessage,
    }
}