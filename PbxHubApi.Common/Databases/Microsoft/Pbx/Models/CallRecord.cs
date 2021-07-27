using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("CallRecord", Schema = "CDR")]
    [Index(nameof(CallEnd), nameof(ChannelClosed), Name = "idxCallEndChannelClosed")]
    [Index(nameof(ChannelDestructed), nameof(PbxIp), Name = "idxChannelDestructed")]
    [Index(nameof(ParentCdrId), Name = "idx_ParentCdrID")]
    public partial class CallRecord
    {
        [Key]
        [Column("CdrID")]
        public int CdrId { get; set; }
        [Column("ParentCdrID")]
        public int? ParentCdrId { get; set; }
        public bool ChannelDestructed { get; set; }
        public bool ChannelMonitored { get; set; }
        [Column("ClientID")]
        public int? ClientId { get; set; }
        [Column("ChannelID")]
        public Guid ChannelId { get; set; }
        [Required]
        [Column("LineID")]
        [StringLength(50)]
        public string LineId { get; set; }
        [Column("CallerID")]
        [StringLength(100)]
        public string CallerId { get; set; }
        [Column("CallerIDName")]
        [StringLength(100)]
        public string CallerIdname { get; set; }
        [StringLength(100)]
        public string ToDial { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime CallStart { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CallAnswer { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CallEnd { get; set; }
        public int? TotalDuration { get; set; }
        public int? CallDuration { get; set; }
        public short? TerminateCode { get; set; }
        public int? LastDialPlan { get; set; }
        [Column("PbxIP")]
        public int? PbxIp { get; set; }
        public bool? ChannelClosed { get; set; }
        [Column("RateDeckID")]
        public int? RateDeckId { get; set; }
        [Column(TypeName = "money")]
        public decimal? CostPerMinute { get; set; }
        [Column(TypeName = "money")]
        public decimal? TotalCost { get; set; }
        public int? BillableSeconds { get; set; }
        [Column("MonitorStorageLocationID")]
        public short? MonitorStorageLocationId { get; set; }
        [Column("UserID")]
        public int? UserId { get; set; }
        [Column("StaticPeerID")]
        public int? StaticPeerId { get; set; }
        public bool? ExternalIncoming { get; set; }
        [Column("ExternalIncomingNumberPoolID")]
        public int? ExternalIncomingNumberPoolId { get; set; }
    }
}
