using System;

namespace PbxHubApi.Common.CampaignsModels
{
    public class Campaign
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int ClientId { get; set; }
        public int DialPlanId { get; set; }
        public long CallerId { get; set; }
        public DateTime StartDialDate { get; set; }
        public bool IsComplete { get; set; }
        public bool IsArchived { get; set; } = false;
        public bool HasRun { get; set; } = false;
    }
}