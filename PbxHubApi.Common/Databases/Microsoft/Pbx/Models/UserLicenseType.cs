using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Table("UserLicenseType", Schema = "Phone")]
    public partial class UserLicenseType
    {
        [Key]
        [Column("LicenseTypeID")]
        public int LicenseTypeId { get; set; }
        [StringLength(20)]
        public string Description { get; set; }
        [Column(TypeName = "money")]
        public decimal? MonthlyCost { get; set; }
        public bool Feature1 { get; set; }
        public bool Feature2 { get; set; }
    }
}
