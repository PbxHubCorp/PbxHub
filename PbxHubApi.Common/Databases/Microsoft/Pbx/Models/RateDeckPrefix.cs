using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("RateDeckPrefix", Schema = "Cost")]
    public partial class RateDeckPrefix
    {
        [Key]
        [Column("RateDeckPrefixID")]
        public int RateDeckPrefixId { get; set; }
        public bool Archived { get; set; }
        [Column("RateDeckID")]
        public short RateDeckId { get; set; }
        [Required]
        [Column("RateDeckPrefix")]
        [StringLength(20)]
        public string RateDeckPrefix1 { get; set; }
        [Column(TypeName = "money")]
        public decimal InterstateRate { get; set; }
        [Column(TypeName = "money")]
        public decimal IntrastateRate { get; set; }
    }
}
