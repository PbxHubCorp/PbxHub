using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PbxHubApi.Database.PbxSoundModels
{
    [Table("SoundFile")]
    public partial class SoundFile
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }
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
