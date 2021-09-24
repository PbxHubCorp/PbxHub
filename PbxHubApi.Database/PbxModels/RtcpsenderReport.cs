using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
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
