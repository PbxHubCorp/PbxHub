using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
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
