using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PbxHubApi.Database.PbxSoundModels
{
    [Table("message", Schema = "voicemail")]
    public partial class Message
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("userkey")]
        public Guid Userkey { get; set; }
        [Column("clientkey")]
        public Guid Clientkey { get; set; }
        [Column("entrydate", TypeName = "timestamp without time zone")]
        public DateTime? Entrydate { get; set; }
        [Required]
        [Column("callinfo")]
        [StringLength(255)]
        public string Callinfo { get; set; }
        [Column("lastaccessdate", TypeName = "timestamp without time zone")]
        public DateTime? Lastaccessdate { get; set; }
        [Column("expirationdate", TypeName = "timestamp without time zone")]
        public DateTime? Expirationdate { get; set; }
        [Column("played")]
        public bool? Played { get; set; }
        [Column("archived")]
        public bool? Archived { get; set; }
        [Column("emailed")]
        public bool? Emailed { get; set; }
        [Column("soundlength")]
        public int Soundlength { get; set; }
        [Column("soundbinary")]
        public byte[] Soundbinary { get; set; }
        [Column("soundkey")]
        public Guid? Soundkey { get; set; }
    }
}
