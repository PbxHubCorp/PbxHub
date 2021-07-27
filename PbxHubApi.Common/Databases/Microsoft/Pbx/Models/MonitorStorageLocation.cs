using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("MonitorStorageLocation")]
    public partial class MonitorStorageLocation
    {
        [Key]
        [Column("MonitorStorageLocationID")]
        public short MonitorStorageLocationId { get; set; }
        [Required]
        [StringLength(50)]
        public string MonitorStorageLocationName { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime EntryDate { get; set; }
        [Column("LocationID")]
        public short LocationId { get; set; }
        public bool Enabled { get; set; }
        [Required]
        [Column("UNCLocation")]
        [StringLength(1000)]
        public string Unclocation { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? LastFileDate { get; set; }
        [Column("MonitorServerIP")]
        public int? MonitorServerIp { get; set; }
        public short? Parent { get; set; }
        public bool Available { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? FailedAt { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? LastPing { get; set; }
        [Column("HeartBeatServerIP")]
        public int? HeartBeatServerIp { get; set; }
    }
}
