using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PbxHubApi.Database.PbxSoundModels
{
    [Table("SoundFile")]
    [Index("Soundid", "Clientid", Name = "idxClientIDSoundID", IsUnique = true)]
    [Index("Soundid", Name = "soundfile_soundid_key", IsUnique = true)]
    public partial class SoundFile
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("soundid")]
        public Guid? Soundid { get; set; }
        [Column("clientid")]
        public int Clientid { get; set; }
        [Column("entrydate", TypeName = "timestamp without time zone")]
        public DateTime? Entrydate { get; set; }
        [Required]
        [Column("soundfileid")]
        [StringLength(255)]
        public string Soundfileid { get; set; }
        [Column("lastaccessdate", TypeName = "timestamp without time zone")]
        public DateTime? Lastaccessdate { get; set; }
        [Column("soundlength")]
        public int Soundlength { get; set; }
        [Column("expirationdate", TypeName = "timestamp without time zone")]
        public DateTime? Expirationdate { get; set; }
        [Column("soundbinary")]
        public byte[] Soundbinary { get; set; }
        [Column("systemsound")]
        public bool? Systemsound { get; set; }
    }
}
