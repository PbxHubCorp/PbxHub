using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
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
