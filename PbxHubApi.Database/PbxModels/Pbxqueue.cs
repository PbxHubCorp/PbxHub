using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
{
    [Table("PBXQueue", Schema = "Queue")]
    public partial class Pbxqueue
    {
        [Key]
        [Column("QueueID")]
        public int QueueId { get; set; }
        public Guid QueueKey { get; set; }
        public Guid ClientKey { get; set; }
        [Required]
        [StringLength(50)]
        public string QueueName { get; set; }
        [Column("AppendCallerIDNameWith")]
        [StringLength(50)]
        public string AppendCallerIdnameWith { get; set; }
        public bool AllowFollowMe { get; set; }
        public short MaxQueueWait { get; set; }
        [Column("QueueTypeID")]
        public byte QueueTypeId { get; set; }
        public byte? OverrideRingTime { get; set; }
        [Required]
        public bool? AllowCallWaiting { get; set; }
        public byte NoAnswerAdvanceTimer { get; set; }
        public bool WrapEnabled { get; set; }
        public short WrapLength { get; set; }
        [Column("ClientID")]
        public int ClientId { get; set; }

        public QueueType QueueType { get; set; }

        /*[InverseProperty(nameof(PbxqueueMember.Queue))]
        public virtual ICollection<PbxqueueMember> PbxqueueMembers { get; set; }*/

        /*[ForeignKey(nameof(QueueTypeId))]
        [InverseProperty(nameof(QueueType.Queue))]
        public virtual QueueType Type {get; set;}*/
    }
}
