using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
{
    [Table("Conference", Schema = "Conference")]
    public partial class Conference
    {
        [Key]
        [Column("ConferenceID")]
        public Guid ConferenceId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime EntryDate { get; set; }
        [Column("PbxIP")]
        public int PbxIp { get; set; }
        public byte Members { get; set; }
    }
}
