using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
{
    [Keyless]
    [Table("TSGDIDList")]
    public partial class Tsgdidlist
    {
        [Column("TSG Number")]
        public double? TsgNumber { get; set; }
        public bool Removable { get; set; }
        public bool InUse { get; set; }
        [Column("InSIP")]
        public bool InSip { get; set; }
        [Column("InPBX")]
        public bool InPbx { get; set; }
        public bool InNotify { get; set; }
    }
}
