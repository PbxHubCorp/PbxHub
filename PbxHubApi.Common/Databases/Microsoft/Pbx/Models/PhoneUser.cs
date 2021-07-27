using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("PhoneUser", Schema = "Phone")]
    [Index(nameof(Extension), Name = "idx_Phone_PhoneUser_Extension")]
    public partial class PhoneUser
    {
        [Key]
        [Column("UserID")]
        public int UserId { get; set; }
        public Guid UserKey { get; set; }
        [Column("ClientID")]
        public int? ClientId { get; set; }
        [Required]
        public bool? Enabled { get; set; }
        public bool Online { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime EntryDate { get; set; }
        public int Extension { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? LastLogin { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? LastPing { get; set; }
        [Column("PbxIP")]
        public int? PbxIp { get; set; }
        [Column("PhoneIP")]
        public int? PhoneIp { get; set; }
        public int? PhonePort { get; set; }
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }
        [Required]
        [StringLength(50)]
        public string LastName { get; set; }
        [Required]
        [StringLength(100)]
        public string Email { get; set; }
        [StringLength(50)]
        public string SipPassword { get; set; }
        [Column("CallerID")]
        [StringLength(50)]
        public string CallerId { get; set; }
        [Column("CallerIDName")]
        [StringLength(50)]
        public string CallerIdname { get; set; }
        public Guid DefaultDialPlan { get; set; }
        public Guid VoicemailDialPlan { get; set; }
        public byte FollowMeDelay { get; set; }
        public Guid FollowMeDialPlan { get; set; }
        public byte RingTime { get; set; }
        public bool VoicemailEnabled { get; set; }
        [Required]
        public bool? MonitorCalls { get; set; }
        public bool? Supervisor { get; set; }
        public DateTime? LastCall { get; set; }
        public bool FollowMeEnabled { get; set; }
        public bool DndEnabled { get; set; }
        [Required]
        public bool? DndAllowed { get; set; }
        public int AuthLevel { get; set; }
        [StringLength(50)]
        public string AuthToken { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? AuthExpire { get; set; }
        public int LicenseType { get; set; }
        public bool Archive { get; set; }
    }
}
