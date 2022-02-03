using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
{
    [Table("OutboundDialPlan", Schema = "Dialer")]
    [Index(nameof(Complete), nameof(StartDialDate), Name = "idxCompleteStartDate")]
    [Index(nameof(PbxIpworkingOn), Name = "idxPBXIP")]
    public partial class OutboundDialPlan
    {
        [Key]
        [Column("OutboundDialPlanID")]
        public int OutboundDialPlanId { get; set; }
        [Required]
        public bool Complete { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime EntryDate { get; set; }
        [Column("ClientID")]
        public int ClientId { get; set; }
        [Column("RemoteIP")]
        public int RemoteIp { get; set; }
        [Column("DialPlanID")]
        public int DialPlanId { get; set; }
        [Column("CallerID")]
        public long CallerId { get; set; }
        [Column("CallerIDName")]
        [StringLength(50)]
        public string CallerIdname { get; set; }
        public byte AttemptsPerNumber { get; set; }
        public short NextAttemptInSeconds { get; set; }
        [Column("ReferenceID")]
        [StringLength(100)]
        public string ReferenceId { get; set; }
        [Column("PbxIPWorkingOn")]
        public int? PbxIpworkingOn { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime StartDialDate { get; set; }
        public byte? RingTime { get; set; }
        [Column("CallerIDNumberPoolID")]
        public int? CallerIdnumberPoolId { get; set; }
        [Column("CallerIDNumberPoolTypeID")]
        public byte? CallerIdnumberPoolTypeId { get; set; }
        [StringLength(200)]
        public string RestrictionCheckUrl { get; set; }
        public bool WrapEnabled { get; set; }
        public short WrapLength { get; set; }
        public string Name { get; set; }
        public int? AgentSelectionType { get; set; }
        public bool Archived { get; set; }
        public DateTime? ArchivedDate { get; set; }
        
    }
}
