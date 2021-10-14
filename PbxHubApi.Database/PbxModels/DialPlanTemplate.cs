using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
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
