using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PbxHubApi.Database.PbxSoundModels
{
    [Table("SoundFile")]
    public partial class SoundFile
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("soundid")]
        public Guid SoundId { get; set; }
        [Column("clientid")]
        public int? ClientId { get; set; }
        [Column("systemsound")]
        public bool SystemSound { get; set; }
        [Column("entrydate")]
        public DateTime EntryDate { get; set; }
        [Column("soundfileid")]
        [StringLength(255)]
        public string SoundFileId { get; set; }
        [Column("lastaccessdate")]
        public DateTime LastAccessDate { get; set; }
        [Column("soundlength")]
        public int? SoundLength { get; set; }
        [Column("expirationdate")]
        public DateTime ExpirationDate { get; set; }
        [Column("soundbinary")]
        public byte[] SoundBinary { get; set; }
    }
}
