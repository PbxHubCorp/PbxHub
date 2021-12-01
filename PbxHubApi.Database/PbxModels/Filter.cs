using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PbxHubApi.Database.PbxModels
{
    [Table("Filter", Schema = "Reporting")]
    public partial class Filter
    {
        [Key]
        [Column("FilterId")]
        public int FilterId { get; set; }
        [Column("ClientId")]
        public int ClientId { get; set; }
        [StringLength(50)]
        public string Name { get; set; }
        [StringLength(10)]
        public string Type { get; set; }
        [Column("StateId")]
        public int StateId { get; set; }
        [Column(TypeName = "bit")]
        public bool IsDeleted { get; set; }
    }
}
