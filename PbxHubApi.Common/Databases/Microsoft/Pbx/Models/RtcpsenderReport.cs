using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Keyless]
    [Table("RTCPSenderReports")]
    public partial class RtcpsenderReport
    {
        [Column("CdrID")]
        public int CdrId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime ClientTime { get; set; }
        public long PacketCount { get; set; }
        public long OctetCount { get; set; }
        public byte? FractionLost { get; set; }
        public int? PacketsLost { get; set; }
        public long? Seq { get; set; }
        public long? Jitter { get; set; }
        public long? LastSenderReport { get; set; }
        public long? DelaySinceLastSenderReport { get; set; }
    }
}
