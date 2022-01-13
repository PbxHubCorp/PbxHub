using System;
using System.ComponentModel.DataAnnotations;
using PbxHub.Common.Campaigns.Enums;

namespace PbxHub.Common.Campaigns
{
    public class AddEditCampaignCommand
    {
        [Required]
        [StringLength(200, ErrorMessage = "Name length can't be more than 200 characters.")]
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