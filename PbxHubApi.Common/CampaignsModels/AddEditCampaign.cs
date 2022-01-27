using System;
using PbxHubApi.Common.CampaignsModels.Enums;
using PbxHubApi.Common.NumberRouteModels;
using PbxHubApi.Common.SoundModels;

namespace PbxHubApi.Common.CampaignsModels
{
    public class AddEditCampaign
    {
        public int Id { get; set; }
        public int ClientId { get; set; }

        public string Name { get; set; }

        public DateTime StartDateTime { get; set; }
        //priority

        public CampaignTypeType CampaignType { get; set; }

        public GreetingSound SoundFile { get; set; }

        public AgentSelectionType AgentSelectionType { get; set; }

        public string PostbackUrl { get; set; }

        //queue
        public long CallerId { get; set; }
        public CallerIdPool CallerIdPool { get; set; }

        public bool HasAmdSoundFile() => CampaignType == CampaignTypeType.MachineDetectionLeaveAutomatedMessage &&
                                         AgentSelectionType == AgentSelectionType.Queue && SoundFile != null;
    }

    // public class AddEditCampaignWithDialPlan
    // {
    //     public int DialPlanId { get; }
    //     public int ClientId { get; }
    //
    //     public string Name { get; }
    //
    //     public DateTime StartDateTime { get; }
    //     //priority
    //
    //     public CampaignTypeType CampaignType { get; }
    //
    //     public GreetingSound SoundFile { get; }
    //
    //     public AgentSelectionType AgentSelectionType { get; }
    //
    //     public string PostbackUrl { get; }
    //
    //     //queue
    //     public long CallerId { get; }
    //
    //     //callerIdPool
    //     public AddEditCampaignWithDialPlan(int dialPlanId, int clientId, string name, DateTime startDateTime,
    //         CampaignTypeType campaignType, AgentSelectionType agentSelectionType, long callerId,
    //         string postbackUrl, GreetingSound soundFile)
    //     {
    //         DialPlanId = dialPlanId;
    //         ClientId = clientId;
    //         Name = name;
    //         StartDateTime = startDateTime;
    //         CampaignType = campaignType;
    //         AgentSelectionType = agentSelectionType;
    //         CallerId = callerId;
    //         PostbackUrl = postbackUrl;
    //         SoundFile = soundFile;
    //     }
    //
    //     public static AddEditCampaignWithDialPlan Create(int dialPlanId, AddEditCampaign addEditCampaign)
    //     {
    //         return new AddEditCampaignWithDialPlan(dialPlanId, addEditCampaign.ClientId, addEditCampaign.Name,
    //             addEditCampaign.StartDateTime, addEditCampaign.CampaignType, addEditCampaign.AgentSelectionType,
    //             addEditCampaign.CallerId, addEditCampaign.PostbackUrl, addEditCampaign.SoundFile);
    //     }
    // }
}