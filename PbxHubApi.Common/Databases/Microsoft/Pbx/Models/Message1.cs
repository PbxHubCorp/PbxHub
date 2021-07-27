using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("Messages", Schema = "Messaging")]
    public partial class Message1
    {
        [Key]
        [Column("MessageID")]
        public long MessageId { get; set; }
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
        [StringLength(50)]
        public string ContentType { get; set; }
        public int? ContentLength { get; set; }
        public string Body { get; set; }
    }
}
