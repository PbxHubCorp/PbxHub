using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("CdrDetail", Schema = "CDR")]
    public partial class CdrDetail
    {
        public int? SegmentNumber { get; set; }
        public int? SegmentType { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? SegmentStarted { get; set; }
        [Column("CdrID")]
        public int? CdrId { get; set; }
        [Column("ParentCdrID")]
        public int? ParentCdrId { get; set; }
        [Column("DialPlanID")]
        public int? DialPlanId { get; set; }
        [Column("QueueID")]
        public int? QueueId { get; set; }
        [Column("UserID")]
        public int? UserId { get; set; }
        [StringLength(50)]
        public string ChannelState { get; set; }
        [Column("LogID")]
        public int? LogId { get; set; }
        [Column("ClientID")]
        public int? ClientId { get; set; }
        [Column("PbxIP")]
        public int? PbxIp { get; set; }
        [Key]
        [Column("CdrDetailID")]
        public int CdrDetailId { get; set; }
        [StringLength(50)]
        public string MiscInfo { get; set; }
    }
}
