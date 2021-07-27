using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("UserStateType", Schema = "Phone")]
    public partial class UserStateType
    {
        [Key]
        [Column("StateTypeID")]
        public byte StateTypeId { get; set; }
        [Required]
        [StringLength(50)]
        public string StateTypeName { get; set; }
    }
}
