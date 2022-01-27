using System;
using PbxHubApi.Common.CampaignsModels.Enums;
using PbxHubApi.Common.NumberRouteModels;
using PbxHubApi.Common.SoundModels;

namespace PbxHubApi.Common.CampaignsModels
{
    public class Campaign
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public CampaignTypeType CampaignType { get; set; }
        public AgentSelectionType AgentSelectionType { get; set; }
        public int ClientId { get; set; }
        public int DialPlanId { get; set; }
        public long CallerId { get; set; }
        public CallerIdPool CallerIdPool { get; set; }
        public DateTime StartDialDate { get; set; }
        public SoundFileDto SoundFile { get; set; }
        public string PostbackUrl { get; set; }
        public bool IsComplete { get; set; }
        public bool Archived { get; set; }
        public bool HasRun { get; set; } = false;
    }
}