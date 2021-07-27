using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("NumberPool", Schema = "Client")]
    public partial class NumberPool
    {
        [Key]
        [Column("NumberPoolID")]
        public int NumberPoolId { get; set; }
        public long PhoneNumber { get; set; }
        [Column("CallerID")]
        public long? CallerId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime EntryDate { get; set; }
        [Column("UserID")]
        public int? UserId { get; set; }
        [Column("DialPlanID")]
        public int? DialPlanId { get; set; }
        [Column("ClientID")]
        public int? ClientId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? AssignDate { get; set; }
        [Column("NumberPoolNameID")]
        public int? NumberPoolNameId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? LastUsedInPoolDateTime { get; set; }
        [StringLength(20)]
        public string Description { get; set; }
    }
}
