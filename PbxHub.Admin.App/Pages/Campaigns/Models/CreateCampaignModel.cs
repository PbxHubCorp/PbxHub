using System;
using System.ComponentModel.DataAnnotations;
using PbxHub.Common.Campaigns;

namespace PbxHub.Admin.App.Pages.Campaigns.Models
{
    public class CreateCampaignModel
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
        public long CallerId { get; set; }
        //callerIdPool
        
    }
}