using System;
using PbxHubApi.Common.CampaignsModels.Enums;

namespace PbxHubApi.Common.CampaignsModels
{
    public class AddEditCampaign
    {
        public int Id { get; set; }
        
        public string Name { get; set; }
        public DateTime StartDateTime { get; set; }
        //priority
        
        public CampaignType CampaignType { get; set; }
        //soundfile
        
        public AgentSelectionType AgentSelectionType { get; set; }
        public string PostbackUrl { get; set; }
        //queue
        public string CallerId { get; set; }
        //callerIdPool
        
    }
}