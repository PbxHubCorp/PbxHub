using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("LoginUser", Schema = "WebService")]
    [Index(nameof(Email), Name = "UQ__LoginUse__A9D105349CBC0EC9", IsUnique = true)]
    public partial class LoginUser
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        public int AuthLevel { get; set; }
        public int ClientId { get; set; }
        public int UserId { get; set; }
        [Required]
        [StringLength(100)]
        public string Email { get; set; }
        [MaxLength(32)]
        public byte[] Hash { get; set; }
        [Column("salt")]
        [MaxLength(32)]
        public byte[] Salt { get; set; }
        public bool Locked { get; set; }
        public bool ChangePasswordPrompt { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? LastLogin { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? LastPassReset { get; set; }
        public int? BadAttempts { get; set; }
        [Column("darkmode")]
        public bool Darkmode { get; set; }
        [Column("archive")]
        public bool Archive { get; set; }
    }
}
