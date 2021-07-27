using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("dpType", Schema = "DialPlan")]
    public partial class DpType
    {
        [Key]
        public int TypeId { get; set; }
        [Required]
        [StringLength(20)]
        public string Description { get; set; }
    }
}
