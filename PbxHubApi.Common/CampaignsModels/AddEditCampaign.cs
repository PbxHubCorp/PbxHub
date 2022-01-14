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
        
    }

    public class AddEditCampaignWithDialPlan
    {
        public int DialPlanId { get; }
        public int ClientId { get; }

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
        public AddEditCampaignWithDialPlan(int dialPlanId, int clientId)
        {
            DialPlanId = dialPlanId;
            ClientId = clientId;
        }

        public static AddEditCampaignWithDialPlan Create(int dialPlanId, AddEditCampaign addEditCampaign)
        {
            // Todo
            return new AddEditCampaignWithDialPlan(dialPlanId, addEditCampaign.ClientId);
        }
    }
}