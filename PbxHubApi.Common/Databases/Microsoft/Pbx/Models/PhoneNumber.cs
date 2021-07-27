using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("PhoneNumbers", Schema = "Client")]
    [Index(nameof(PhoneNumber1), Name = "UQ__PhoneNum__85FB4E38A5865E42", IsUnique = true)]
    public partial class PhoneNumber
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }
        public int ClientId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime EntryDate { get; set; }
        [Column("PhoneNumber")]
        public long PhoneNumber1 { get; set; }
    }
}
