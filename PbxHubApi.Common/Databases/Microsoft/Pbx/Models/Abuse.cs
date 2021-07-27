using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("Abuse", Schema = "Client")]
    public partial class Abuse
    {
        [Key]
        [Column("ID")]
        public short Id { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime EntryDate { get; set; }
        public long PhoneNumber { get; set; }
        public int ClientId { get; set; }
    }
}
