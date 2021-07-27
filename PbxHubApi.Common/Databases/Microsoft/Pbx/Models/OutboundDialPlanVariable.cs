using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("OutboundDialPlanVariables", Schema = "Dialer")]
    [Index(nameof(OutboundDialPlanId), Name = "idxDialPlanID")]
    public partial class OutboundDialPlanVariable
    {
        [Key]
        [Column("OutboundDialPlanVariableID")]
        public int OutboundDialPlanVariableId { get; set; }
        [Column("OutboundDialPlanID")]
        public int OutboundDialPlanId { get; set; }
        [Required]
        [StringLength(50)]
        public string Name { get; set; }
        [StringLength(4000)]
        public string Value { get; set; }
    }
}
