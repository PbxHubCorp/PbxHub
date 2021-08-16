using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
{
    [Table("SilverPhoneLogType", Schema = "Phone")]
    public partial class SilverPhoneLogType
    {
        [Key]
        [Column("SilverPhoneLogTypeID")]
        public byte SilverPhoneLogTypeId { get; set; }
        [Required]
        [StringLength(50)]
        public string LogTypeName { get; set; }
    }
}
