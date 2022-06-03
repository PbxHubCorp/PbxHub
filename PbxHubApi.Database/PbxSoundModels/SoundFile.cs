using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PbxHubApi.Database.PbxSoundModels
{
    [Table("SoundFile")]
    [Index("SoundId", "ClientId", Name = "idxClientIDSoundID", IsUnique = true)]
    [Index("SoundId", Name = "soundfile_soundid_key", IsUnique = true)]
    public partial class SoundFile
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("soundid")]
        public Guid SoundId { get; set; }
        [Column("clientid")]
        public int ClientId { get; set; }
        [Column("entrydate", TypeName = "timestamp without time zone")]
        public DateTime EntryDate { get; set; }
        [Required]
        [Column("soundfileid")]
        [StringLength(255)]
        public string SoundFileId { get; set; }
        [Column("lastaccessdate", TypeName = "timestamp without time zone")]
        public DateTime LastAccessDate { get; set; }
        [Column("soundlength")]
        public int SoundLength { get; set; }
        [Column("expirationdate", TypeName = "timestamp without time zone")]
        public DateTime ExpirationDate { get; set; }
        [Column("soundbinary")]
        public byte[] SoundBinary { get; set; }
        [Column("systemsound")]
        public bool SystemSound { get; set; }
    }
}
