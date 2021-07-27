using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("Log", Schema = "Logging")]
    [Index(nameof(ChannelId), Name = "ChannelID")]
    public partial class Log
    {
        [Column(TypeName = "datetime")]
        public DateTime EntryDate { get; set; }
        public int TimeStamp { get; set; }
        [Column("ClientID")]
        public int ClientId { get; set; }
        [Column("ChannelID")]
        public Guid? ChannelId { get; set; }
        [Column("LogLevelID")]
        public byte LogLevelId { get; set; }
        [Column("PbxIP")]
        public int PbxIp { get; set; }
        [Column("CPULevel")]
        public int Cpulevel { get; set; }
        public short WorkerThreads { get; set; }
        public short CompletionPortThreads { get; set; }
        public bool IsThreadPoolThread { get; set; }
        [Column("ManagedThreadID")]
        public int ManagedThreadId { get; set; }
        [StringLength(8000)]
        public string LogText { get; set; }
        [Key]
        [Column("LogID")]
        public long LogId { get; set; }
    }
}
