using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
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
