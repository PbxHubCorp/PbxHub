using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
{
    [Table("AuthLevel", Schema = "WebService")]
    public partial class AuthLevel
    {
        [Key]
        [Column("AuthLevel")]
        public int AuthLevel1 { get; set; }
        [Required]
        [StringLength(50)]
        public string Description { get; set; }
    }
}
