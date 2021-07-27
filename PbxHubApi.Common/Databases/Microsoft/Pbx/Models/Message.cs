using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("Message", Schema = "Messaging")]
    public partial class Message
    {
        [Key]
        [Column("MessageID")]
        public long MessageId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime EntryDate { get; set; }
    }
}
