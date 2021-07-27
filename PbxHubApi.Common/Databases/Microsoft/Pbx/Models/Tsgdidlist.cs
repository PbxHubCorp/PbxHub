using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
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
