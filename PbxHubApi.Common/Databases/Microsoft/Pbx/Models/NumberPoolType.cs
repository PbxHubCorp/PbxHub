using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("NumberPoolType", Schema = "Client")]
    public partial class NumberPoolType
    {
        [Key]
        [Column("NumberPoolTypeID")]
        public byte NumberPoolTypeId { get; set; }
        [Required]
        [StringLength(50)]
        public string NumberPoolTypeName { get; set; }
    }
}
