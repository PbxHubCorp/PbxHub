using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Keyless]
    [Table("DialPlanTemplates", Schema = "DialPlan")]
    public partial class DialPlanTemplate
    {
        [Column("DialPlanTemplateID")]
        public int DialPlanTemplateId { get; set; }
        [Column("DialPlanID")]
        public int DialPlanId { get; set; }
        [Required]
        [StringLength(20)]
        public string TemplatePlanName { get; set; }
        public int DialPlanTypeId { get; set; }
    }
}
