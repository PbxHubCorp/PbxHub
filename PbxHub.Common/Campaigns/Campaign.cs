using System;
using PbxHub.Common.CallerIdPools;
using PbxHub.Common.Campaigns.Enums;
using PbxHub.Common.Queues;
using PbxHub.Common.Sounds;

namespace PbxHub.Common.Campaigns
{
    public class Campaign
    {
        public AgentSelectionType AgentSelectionType { get; set; }
        public bool Archived { get; set; }
        public long CallerId { get; set; }
        public CallerIdPool CallerIdPool { get; set; }
        public CampaignType CampaignType { get; set; }
        public int ClientId { get; set; }
        public int DialPlanId { get; set; }
        public bool HasRun { get; set; }
        public int Id { get; set; }
        public bool IsComplete { get; set; }
        public string Name { get; set; }
        public string PostbackUrl { get; set; }
        public Queue Queue { get; set; }
        public byte RingTime { get; set; }
        public SoundFile SoundFile { get; set; }
        public DateTime StartDialDate { get; set; }
        public bool WrapEnabled { get; set; }
        public short WrapLength { get; set; }
    }
}
