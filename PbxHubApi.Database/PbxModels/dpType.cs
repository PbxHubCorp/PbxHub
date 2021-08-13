using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
{
    [Table("dpType", Schema = "DialPlan")]
    public partial class DpType
    {
        [Key]
        public int TypeId { get; set; }
        [Required]
        [StringLength(20)]
        public string Description { get; set; }
    }
}
