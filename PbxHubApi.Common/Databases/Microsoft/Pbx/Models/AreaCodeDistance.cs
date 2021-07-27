using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("AreaCodeDistance")]
    [Index(nameof(SecondAreaCode), Name = "idx_AreaCodesDistance")]
    public partial class AreaCodeDistance
    {
        [Key]
        [Column("AreaCodeDistanceID")]
        public int AreaCodeDistanceId { get; set; }
        public short AreaCode { get; set; }
        public short SecondAreaCode { get; set; }
        public double Distance { get; set; }
    }
}
