using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("PBX_StaticPeer")]
    public partial class PbxStaticPeer
    {
        [Key]
        [Column("StaticPeerID")]
        public int StaticPeerId { get; set; }
        public Guid StaticPeerKey { get; set; }
        [Required]
        [StringLength(500)]
        public string StaticPeerName { get; set; }
        [Required]
        [StringLength(50)]
        public string Address { get; set; }
        public short Port { get; set; }
        public bool DefaultRoute { get; set; }
        public short MaxChannels { get; set; }
        [StringLength(50)]
        public string BindServer { get; set; }
        public Guid DefaultDialPlan { get; set; }
        public byte RingTime { get; set; }
        [Column("RateDeckID")]
        public byte? RateDeckId { get; set; }
        public bool Enabled { get; set; }
        [Column("providerprefix")]
        [StringLength(50)]
        public string Providerprefix { get; set; }
    }
}
