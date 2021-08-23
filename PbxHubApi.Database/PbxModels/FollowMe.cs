using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
{
    [Table("FollowMe", Schema = "Phone")]
    public partial class FollowMe
    {
        [Key]
        [Column("FollowMeID")]
        public int FollowMeId { get; set; }
        [Column("UserID")]
        public int? UserId { get; set; }
        [Required]
        [StringLength(50)]
        public string DialString { get; set; }
    }
}
