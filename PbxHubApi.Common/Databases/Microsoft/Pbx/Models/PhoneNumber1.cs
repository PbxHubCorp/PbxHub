using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("PhoneNumber", Schema = "Dialer")]
    [Index(nameof(OutboundDialPlanId), nameof(AttemptsRemaining), Name = "idxOutboundDPAttempts")]
    public partial class PhoneNumber1
    {
        [Key]
        [Column("PhoneNumberID")]
        public int PhoneNumberId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime EntryDate { get; set; }
        [Column("OutboundDialPlanID")]
        public int OutboundDialPlanId { get; set; }
        public long PhoneNumber { get; set; }
        public byte AttemptsRemaining { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime NextDialAttempt { get; set; }
        [StringLength(1000)]
        public string MiscInfo { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? LastDialAttempt { get; set; }
        [Column("PbxIPWorkingOn")]
        public int? PbxIpworkingOn { get; set; }
    }
}
