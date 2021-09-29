using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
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

        /*[ForeignKey(nameof(QueueId))]
        [InverseProperty(nameof(Pbxqueue.PbxqueueMembers))]
        public virtual Pbxqueue Queue { get; set; }*/
    }
}
