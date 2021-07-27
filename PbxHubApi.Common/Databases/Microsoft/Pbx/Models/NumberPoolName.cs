using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("NumberPoolName", Schema = "Client")]
    public partial class NumberPoolName
    {
        [Key]
        [Column("NumberPoolNameID")]
        public int NumberPoolNameId { get; set; }
        [Column("ClientID")]
        public int ClientId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime EntryDate { get; set; }
        [Required]
        [Column("NumberPoolName")]
        [StringLength(50)]
        public string NumberPoolName1 { get; set; }
        [Column("DefaultNumberPoolTypeID")]
        public byte DefaultNumberPoolTypeId { get; set; }
        public int? DialPlanId { get; set; }
    }
}
