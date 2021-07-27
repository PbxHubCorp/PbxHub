using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("CurrentChannels", Schema = "CDR")]
    public partial class CurrentChannel
    {
        [Key]
        [Column("ChannelID")]
        public Guid ChannelId { get; set; }
        [Column("CdrID")]
        public int? CdrId { get; set; }
        [Column("ClientID")]
        public int? ClientId { get; set; }
        [Column("PbxIP")]
        public int PbxIp { get; set; }
        [Column("UserID")]
        public int? UserId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime ChannelStart { get; set; }
        public bool? Closed { get; set; }
    }
}
