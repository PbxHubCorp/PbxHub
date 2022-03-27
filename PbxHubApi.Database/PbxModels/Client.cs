using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
{
    [Table("Client")]
    public partial class Client
    {
        [Key]
        [Column("ClientID")]
        public int ClientId { get; set; }
        public Guid LicenseKey { get; set; }
        [Required]
        [StringLength(100)]
        public string ClientName { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime EntryDate { get; set; }
        [Column("CallerID")]
        [StringLength(50)]
        public string CallerId { get; set; }
        [Column("CallerIDName")]
        [StringLength(50)]
        public string CallerIdname { get; set; }
        [StringLength(200)]
        public string CallStatusPostback { get; set; }
        [StringLength(200)]
        public string DialerUrl { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? NextDialerQuery { get; set; }
        [Column("MaxDialerCPR")]
        public int? MaxDialerCpr { get; set; }
        public int? TimeBetweenEachDialerQueryInSeconds { get; set; }
        [StringLength(50)]
        public string LastDialerServerName { get; set; }
        public bool? DialerHandled { get; set; }
        [StringLength(500)]
        public string AdministratorEmail { get; set; }
        [Column("RateDeckID")]
        public int? RateDeckId { get; set; }
        [StringLength(200)]
        public string AgentStatusPostback { get; set; }
        [Column("DedicatedPBX")]
        [StringLength(200)]
        public string DedicatedPbx { get; set; }
        public int CallReportingHistory { get; set; }
        public int CallRecordingHistory { get; set; }
        public int? ParentClient { get; set; }
        public int AdvancedUsers { get; set; }
        public int MidLevelUsers { get; set; }
        public int BasicLevelUsers { get; set; }
        [Required]
        public bool? Reporting { get; set; }
        [Required]
        public bool? CallRecording { get; set; }
        [Required]
        [Column("tts")]
        public bool? Tts { get; set; }
        [Required]
        [Column("sms")]
        public bool? Sms { get; set; }
        [Required]
        public bool? KeyEnabled { get; set; }
        public bool Archive { get; set; }
        [Column("PbxControlUrl")]
        [StringLength(200)]
        public string PbxControlUrl { get; set; }
    }
}
