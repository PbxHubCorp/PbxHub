using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("SilverPhoneLogType", Schema = "Phone")]
    public partial class SilverPhoneLogType
    {
        [Key]
        [Column("SilverPhoneLogTypeID")]
        public byte SilverPhoneLogTypeId { get; set; }
        [Required]
        [StringLength(50)]
        public string LogTypeName { get; set; }
    }
}
