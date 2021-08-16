using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
{
    [Table("Applications", Schema = "DialPlan")]
    public partial class Application
    {
        [Key]
        [Column("ApplicationID")]
        public int ApplicationId { get; set; }
        [Required]
        [StringLength(50)]
        public string ApplicationName { get; set; }
        public bool BackgroundApplication { get; set; }
    }
}
