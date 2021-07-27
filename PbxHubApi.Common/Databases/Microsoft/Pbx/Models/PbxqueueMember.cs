using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("PBXQueueMember", Schema = "Queue")]
    public partial class PbxqueueMember
    {
        [Key]
        [Column("PBXQueueMemberID")]
        public int PbxqueueMemberId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime EntryDate { get; set; }
        [Column("QueueID")]
        public int QueueId { get; set; }
        [Column("UserID")]
        public int UserId { get; set; }
        public int CallCount { get; set; }
        public byte Priority { get; set; }
        public int? MaxCallsPerDay { get; set; }

        [ForeignKey(nameof(QueueId))]
        [InverseProperty(nameof(Pbxqueue.PbxqueueMembers))]
        public virtual Pbxqueue Queue { get; set; }
    }
}
