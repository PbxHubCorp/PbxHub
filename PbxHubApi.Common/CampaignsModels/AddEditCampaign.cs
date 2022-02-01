using System;
using PbxHubApi.Common.CampaignsModels.Enums;
using PbxHubApi.Common.NumberRouteModels;
using PbxHubApi.Common.QueueModels;
using PbxHubApi.Common.SoundModels;

namespace PbxHubApi.Common.CampaignsModels
{
    public class AddEditCampaign
    {
        public AgentSelectionType AgentSelectionType { get; set; }
        
        public long CallerId { get; set; }
        
        public CallerIdPool CallerIdPool { get; set; }
        
        public CampaignTypeType CampaignType { get; set; }
        
        public int ClientId { get; set; }
        
        public int Id { get; set; }
        
        public string Name { get; set; }

        public string PostbackUrl { get; set; }

        //priority
        public QueueDto Queue { get; set; }
        
        public byte RingTime { get; set; }
        
        public GreetingSound SoundFile { get; set; }
        
        public DateTime StartDialDate { get; set; }
        
        public bool WrapEnabled { get; set; }

        public short WrapLength { get; set; }

        public bool HasAmdSoundFile() => CampaignType == CampaignTypeType.MachineDetectionLeaveAutomatedMessage &&
                                         AgentSelectionType == AgentSelectionType.Queue && SoundFile != null;
    }
}