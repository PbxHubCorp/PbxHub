using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("LogLevel", Schema = "Logging")]
    public partial class LogLevel
    {
        [Key]
        [Column("LogLevelID")]
        public byte LogLevelId { get; set; }
        [Required]
        [StringLength(50)]
        public string LogLevelName { get; set; }
    }
}
