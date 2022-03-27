using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
{
    [Table("NumberPoolType", Schema = "Client")]
    public partial class NumberPoolType
    {
        [Key]
        [Column("NumberPoolTypeID")]
        public byte NumberPoolTypeId { get; set; }
        [Required]
        [StringLength(50)]
        public string NumberPoolTypeName { get; set; }
    }
}
