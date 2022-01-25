using System;
using PbxHubApi.Common.CampaignsModels.Enums;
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

        public SoundFileDto SoundFile { get; set; }

        public AgentSelectionType AgentSelectionType { get; set; }

        public string PostbackUrl { get; set; }

        //queue
        public long CallerId { get; set; }
        //callerIdPool

        public bool HasAmdSoundFile() => CampaignType == CampaignTypeType.MachineDetectionLeaveAutomatedMessage &&
                                         AgentSelectionType == AgentSelectionType.Queue && SoundFile != null;
    }

    public class AddEditCampaignWithDialPlan
    {
        public int DialPlanId { get; }
        public int ClientId { get; }

        public string Name { get; }

        public DateTime StartDateTime { get; }
        //priority

        public CampaignTypeType CampaignType { get; }

        public SoundFileDto SoundFile { get; }

        public AgentSelectionType AgentSelectionType { get; }

        public string PostbackUrl { get; }

        //queue
        public long CallerId { get; }

        //callerIdPool
        public AddEditCampaignWithDialPlan(int dialPlanId, int clientId, string name, DateTime startDateTime,
            CampaignTypeType campaignType, AgentSelectionType agentSelectionType, long callerId,
            string postbackUrl = null, SoundFileDto soundFile = null)
        {
            DialPlanId = dialPlanId;
            ClientId = clientId;
            Name = name;
            StartDateTime = startDateTime;
            CampaignType = campaignType;
            AgentSelectionType = agentSelectionType;
            CallerId = callerId;
            PostbackUrl = postbackUrl;
            SoundFile = soundFile;
        }

        public static AddEditCampaignWithDialPlan Create(int dialPlanId, AddEditCampaign addEditCampaign)
        {
            return new AddEditCampaignWithDialPlan(dialPlanId, addEditCampaign.ClientId, addEditCampaign.Name,
                addEditCampaign.StartDateTime, addEditCampaign.CampaignType, addEditCampaign.AgentSelectionType,
                addEditCampaign.CallerId, addEditCampaign.PostbackUrl, addEditCampaign.SoundFile);
        }
    }
}