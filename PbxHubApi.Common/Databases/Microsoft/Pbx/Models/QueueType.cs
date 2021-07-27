using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("QueueType", Schema = "Queue")]
    public partial class QueueType
    {
        [Key]
        [Column("QueueTypeID")]
        public byte QueueTypeId { get; set; }
        [Required]
        [StringLength(50)]
        public string QueueTypeName { get; set; }
    }
}
