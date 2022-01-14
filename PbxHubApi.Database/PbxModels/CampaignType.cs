using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PbxHubApi.Database.PbxModels
{
    [Table("CampaignType", Schema = "Dialer")]
    public class CampaignType
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }
    }
}