using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
{
    [Table("CallStateFilter", Schema = "Reporting")]
    public class CallStateFilter
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }
        [Column("ClientId")]
        public int ClientId { get; set; }
        [Column("CallDirection")]
        public int CallDirection { get; set; }
        public string Users { get; set; }
        public string Queues { get; set; }
        public string CallFlows { get; set; }
        public string Numbers { get; set; }
        public string CallerIds { get; set; }
        public string TimeSpan { get; set; }
        public int CallResult { get; set; }
        public int MinLength { get; set; }
        public int MaxLength { get; set; }
        public string Fields { get; set; }
        public string IncludeSegment { get; set; }
        public string SegmentFields { get; set; }
        [Column(TypeName = "bit")]
        public bool IsDeleted { get; set; }
    }
}
