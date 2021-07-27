using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Keyless]
    [Table("IncomingOld")]
    public partial class IncomingOld
    {
        public long? PhoneNumber { get; set; }
        [Column("CallerID")]
        public long? CallerId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime EntryDate { get; set; }
        [Column("UserID")]
        public Guid? UserId { get; set; }
        [Column("DialPlanID")]
        public Guid? DialPlanId { get; set; }
        [Column("ClientID")]
        public int? ClientId { get; set; }
        [Column("ClientIDOld")]
        public Guid? ClientIdold { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? AssignDate { get; set; }
    }
}
