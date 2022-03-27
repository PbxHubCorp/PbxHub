using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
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
