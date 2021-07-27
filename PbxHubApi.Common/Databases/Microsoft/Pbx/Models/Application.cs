using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("Applications", Schema = "DialPlan")]
    public partial class Application
    {
        [Key]
        [Column("ApplicationID")]
        public int ApplicationId { get; set; }
        [Required]
        [StringLength(50)]
        public string ApplicationName { get; set; }
        public bool BackgroundApplication { get; set; }
    }
}
