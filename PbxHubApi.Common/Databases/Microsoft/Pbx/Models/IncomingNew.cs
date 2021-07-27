using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Keyless]
    [Table("IncomingNew")]
    public partial class IncomingNew
    {
        [Required]
        [StringLength(50)]
        public string IncomingPhone { get; set; }
    }
}
