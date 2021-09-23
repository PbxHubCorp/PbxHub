using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
{
    [Table("PhoneNumberDial", Schema = "Dialer")]
    [Index(nameof(DialerBatchId), Name = "idxDialerBatchIDPhoneNumberIDDialDateTime")]
    [Index(nameof(PbxIpworkingOn), nameof(DialerBatchId), nameof(CdrId), Name = "idxPbxIPDialerBatchCDR")]
    [Index(nameof(CdrId), Name = "idx_PhoneNumberDial_CdrID")]
    public partial class PhoneNumberDial
    {
        [Key]
        [Column("PhoneNumberDialID")]
        public int PhoneNumberDialId { get; set; }
        [Column("DialerBatchID")]
        public short? DialerBatchId { get; set; }
        [Column("PhoneNumberID")]
        public int PhoneNumberId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime DialDateTime { get; set; }
        public byte AttemptNumber { get; set; }
        [Column("PbxIPWorkingOn")]
        public int? PbxIpworkingOn { get; set; }
        [Column("CdrID")]
        public int? CdrId { get; set; }
        public bool CallRestricted { get; set; }
    }
}
