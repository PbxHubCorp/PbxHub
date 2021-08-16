using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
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
