using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("PBXQueueSupervisor", Schema = "Queue")]
    public partial class PbxqueueSupervisor
    {
        [Key]
        [Column("PBXQueueSupervisorID")]
        public int PbxqueueSupervisorId { get; set; }
        public DateTime EntryDate { get; set; }
        [Column("QueueID")]
        public int QueueId { get; set; }
        [Column("UserID")]
        public int UserId { get; set; }
    }
}
