using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
{
    [Table("Conversation", Schema = "Messaging")]
    public partial class Conversation
    {
        [Key]
        [Column("ConversationID")]
        public long ConversationId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime EntryDate { get; set; }
        [Column("FromUserID")]
        public int? FromUserId { get; set; }
        [Column("ToUserID")]
        public int? ToUserId { get; set; }
        [StringLength(10)]
        public string ToNumber { get; set; }
        [StringLength(10)]
        public string FromNumber { get; set; }
        [Required]
        public bool? Active { get; set; }
    }
}
