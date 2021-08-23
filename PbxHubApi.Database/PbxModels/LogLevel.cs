using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
{
    [Table("LogLevel", Schema = "Logging")]
    public partial class LogLevel
    {
        [Key]
        [Column("LogLevelID")]
        public byte LogLevelId { get; set; }
        [Required]
        [StringLength(50)]
        public string LogLevelName { get; set; }
    }
}
