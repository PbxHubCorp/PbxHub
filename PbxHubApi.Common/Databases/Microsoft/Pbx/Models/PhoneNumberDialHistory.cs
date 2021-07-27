using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("PhoneNumberDialHistory", Schema = "Dialer")]
    public partial class PhoneNumberDialHistory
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
        public DateTime ArchivedDate { get; set; }
    }
}
