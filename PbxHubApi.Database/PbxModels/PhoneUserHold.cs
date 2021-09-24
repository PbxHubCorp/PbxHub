using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
{
    [Keyless]
    [Table("PhoneUserHold", Schema = "Queue")]
    public partial class PhoneUserHold
    {
        [Column("UserID")]
        public int UserId { get; set; }
        public DateTime HoldExpire { get; set; }
    }
}
