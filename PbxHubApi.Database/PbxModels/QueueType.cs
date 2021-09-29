using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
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
        public List<Pbxqueue> Queues { get; set; }

        /*[InverseProperty(nameof(Pbxqueue.Type))]
        public virtual Pbxqueue Queue { get; set; }*/
    }
}
