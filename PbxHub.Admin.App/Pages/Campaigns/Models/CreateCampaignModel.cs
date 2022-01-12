using System;
using System.ComponentModel.DataAnnotations;

namespace PbxHub.Admin.App.Pages.Campaigns.Models
{
    public class CreateCampaignRequest
    {
        [Required]
        [StringLength(200, ErrorMessage = "Name length can't be more than 200 characters.")]
        public string Name { get; set; }
        public DateTime StartDateTime { get; set; }
        //priority
        //type
        //soundfile
        //agentselectionType
        public string PostbackUrl { get; set; }
        //queue
        public long CallerId { get; set; }
        //callerIdPool
        
    }
}