using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
{
    [Table("Report", Schema = "Reporting")]
    public partial class Report
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }
        [Column("ClientId")]
        public int ClientId { get; set; }
        [StringLength(50)]
        public string Name { get; set; }
        [Column("Delivery")]
        public int Delivery { get; set; }
        [Column("Type")]
        public int Type { get; set; }
        [Column("Schedule")]
        public int Schedule { get; set; }
        [Column("FilterId")]
        public int FilterId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime Time { get; set; }
        [Column(TypeName = "bit")]
        public bool? IsDeleted { get; set; }
        public Guid? ReportGuid { get; set; }
    }
}
