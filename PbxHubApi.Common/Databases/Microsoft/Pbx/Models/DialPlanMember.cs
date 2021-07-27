using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("DialPlanMember", Schema = "DialPlan")]
    public partial class DialPlanMember
    {
        [Key]
        [Column("PlanMemberID")]
        public int PlanMemberId { get; set; }
        [Column(TypeName = "smalldatetime")]
        public DateTime EntryDate { get; set; }
        [Column("DialPlanID")]
        public int DialPlanId { get; set; }
        [StringLength(50)]
        public string DialPlanExtension { get; set; }
        public short ExtensionLineNum { get; set; }
        [Column("ApplicationID")]
        public int ApplicationId { get; set; }
        [StringLength(100)]
        public string Note { get; set; }
        [StringLength(5000)]
        public string SpecialArgs { get; set; }
    }
}
