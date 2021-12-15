using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace PbxHubApi.Database.PbxModels
{
    [Table("UserStateFilter", Schema = "Reporting")]
    public class UserStateFilter
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }
        [Column("ClientId")]
        public int ClientId { get; set; }
        public string FilterMode { get; set; }
        public string States { get; set; }
        public string CallCounts { get; set; }
        public string MissedCallCounts { get; set; }
        public string AnsweredCallCounts { get; set; }
        public string Queues { get; set; }
        public string Users { get; set; }
        public string NumberRoutes { get; set; }
        public string InboundCallerId { get; set; }
        [Column(TypeName = "bit")]
        public bool IsDeleted { get; set; }
        public string TimeSpan { get; set; }
    }
}
