using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PbxHubApi.Database.PbxModels
{
    [Table("CampaignTypeDialPlan", Schema = "Dialer")]
    public class CampaignTypeDialPlan
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }
        
        [Required]
        [Column("CampaignTypeID")]
        public int CampaignTypeId { get; set; }
        
        [Required]
        public bool IsPostback { get; set; }
        
        [Column("DialPlanID")]
        public int? DialPlanId { get; set; }
        
    }
}