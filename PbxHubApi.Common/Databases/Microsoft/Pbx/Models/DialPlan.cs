using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("DialPlan", Schema = "DialPlan")]
    public partial class DialPlan
    {
        [Key]
        [Column("DialPlanID")]
        public int DialPlanId { get; set; }
        public Guid DialPlanKey { get; set; }
        [Required]
        [StringLength(50)]
        public string PlanName { get; set; }
        [Column("ClientID")]
        public int? ClientId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime EntryDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ExpirationDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? LastUseDate { get; set; }
        public int? Type { get; set; }
        public int? TimeZoneId { get; set; }
    }
}
