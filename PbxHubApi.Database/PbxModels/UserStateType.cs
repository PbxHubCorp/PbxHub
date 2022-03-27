using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
{
    [Table("UserStateType", Schema = "Phone")]
    public partial class UserStateType
    {
        [Key]
        [Column("StateTypeID")]
        public byte StateTypeId { get; set; }
        [Required]
        [StringLength(50)]
        public string StateTypeName { get; set; }
    }
}
