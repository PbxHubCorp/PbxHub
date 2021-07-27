using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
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
