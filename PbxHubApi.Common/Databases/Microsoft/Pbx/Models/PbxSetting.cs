using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("PBX_Settings")]
    public partial class PbxSetting
    {
        [Key]
        [Column("PbxIP")]
        public int PbxIp { get; set; }
        [Required]
        [Column("PBXMachineName")]
        [StringLength(50)]
        public string PbxmachineName { get; set; }
        public bool Active { get; set; }
        public bool AllowRegistrations { get; set; }
        public short MaxSessions { get; set; }
        public Guid PreferredStaticPeer { get; set; }
        [Required]
        [Column("CDRServer")]
        [StringLength(50)]
        public string Cdrserver { get; set; }
        public bool AllowOutboundDialPlan { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? LastStartDateTime { get; set; }
        public short MaxDialerSessions { get; set; }
        public bool RecHeartBeatServer { get; set; }
        [StringLength(50)]
        public string LogServer { get; set; }
    }
}
