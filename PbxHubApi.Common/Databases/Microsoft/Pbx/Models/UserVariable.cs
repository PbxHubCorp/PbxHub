using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("UserVariable", Schema = "Phone")]
    public partial class UserVariable
    {
        [Key]
        [Column("UserVariableID")]
        public int UserVariableId { get; set; }
        [Column("UserID")]
        public int? UserId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime EntryDate { get; set; }
        [Required]
        [StringLength(100)]
        public string VariableName { get; set; }
        [Required]
        [StringLength(4000)]
        public string VariableValue { get; set; }
    }
}
