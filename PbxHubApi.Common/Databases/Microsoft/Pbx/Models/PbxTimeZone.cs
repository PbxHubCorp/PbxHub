using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("PbxTimeZone")]
    public partial class PbxTimeZone
    {
        [Key]
        [Column("PbxTimeZoneID")]
        public int PbxTimeZoneId { get; set; }
        [Required]
        [Column("TimeZoneID")]
        [StringLength(250)]
        public string TimeZoneId { get; set; }
        [StringLength(250)]
        public string StandardName { get; set; }
    }
}
