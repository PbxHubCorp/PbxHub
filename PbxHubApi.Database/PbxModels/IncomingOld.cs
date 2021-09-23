using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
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
