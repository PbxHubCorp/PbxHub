using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("SilverPhoneLog", Schema = "Phone")]
    public partial class SilverPhoneLog
    {
        [Key]
        [Column("SilverPhoneLogID")]
        public int SilverPhoneLogId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime EntryDate { get; set; }
        [Column("RemoteIP")]
        public int RemoteIp { get; set; }
        [Column("UserID")]
        public Guid UserId { get; set; }
        [Column("SilverPhoneLogTypeID")]
        public byte SilverPhoneLogTypeId { get; set; }
        [Required]
        [StringLength(4000)]
        public string Message { get; set; }
    }
}
