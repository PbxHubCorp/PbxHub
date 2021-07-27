using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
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
