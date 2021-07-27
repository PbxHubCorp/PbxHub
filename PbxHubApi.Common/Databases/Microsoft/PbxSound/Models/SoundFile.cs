using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.PbxSound.Models
{
    [Keyless]
    [Table("SoundFile")]
    public partial class SoundFile
    {
        [Column("SoundID")]
        public Guid SoundId { get; set; }
        [Column("ClientID")]
        public int? ClientId { get; set; }
        public bool SystemSound { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime EntryDate { get; set; }
        [Column("SoundFileID")]
        [StringLength(255)]
        public string SoundFileId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime LastAccessDate { get; set; }
        public int? SoundLength { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime ExpirationDate { get; set; }
        [Required]
        public byte[] SoundBinary { get; set; }
    }
}
