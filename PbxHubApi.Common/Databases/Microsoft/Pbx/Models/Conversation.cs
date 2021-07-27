using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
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
