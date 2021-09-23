using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
{
    [Keyless]
    [Table("IncomingNew")]
    public partial class IncomingNew
    {
        [Required]
        [StringLength(50)]
        public string IncomingPhone { get; set; }
    }
}
