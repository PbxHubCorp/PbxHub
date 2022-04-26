using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Database.PbxModels
{
    [Keyless]
    [Table("SqlTime")]
    public partial class SqlTime
    {
        [Column(TypeName = "datetime")]
        public DateTime? ServerTime { get; set; }
    }
}
