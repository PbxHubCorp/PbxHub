using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
{
    [Table("RateDeck", Schema = "Cost")]
    public partial class RateDeck
    {
        [Key]
        [Column("RateDeckID")]
        public byte RateDeckId { get; set; }
        [Required]
        [StringLength(50)]
        public string RateDeckName { get; set; }
    }
}
