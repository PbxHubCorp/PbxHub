using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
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
