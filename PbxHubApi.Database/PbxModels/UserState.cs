using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
{
    [Table("UserState", Schema = "Phone")]
    public partial class UserState
    {
        [Key]
        [Column("UserID")]
        public int UserId { get; set; }
        [Column("UserState")]
        public byte UserState1 { get; set; }
        public DateTime SysStartTime { get; set; }
        public DateTime SysEndTime { get; set; }
    }
}
