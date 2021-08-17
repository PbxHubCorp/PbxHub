using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
{
    [Table("Abuse", Schema = "Client")]
    public partial class Abuse
    {
        [Key]
        [Column("ID")]
        public short Id { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime EntryDate { get; set; }
        public long PhoneNumber { get; set; }
        public int ClientId { get; set; }
        [Required]
        public bool? Inbound { get; set; }
        [Required]
        public bool? Outbound { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? Expiration { get; set; }
        [StringLength(20)]
        public string Description { get; set; }
        public int? UserId { get; set; }
    }
}
