using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace PbxHubApi.Common.Databases.Microsoft.Pbx.Models
{
    [Keyless]
    [Table("DIDList")]
    public partial class Didlist
    {
        [Column("NPA")]
        public int? Npa { get; set; }
        [Column("****Black/Red Notations - Previous DID Orders")]
        [StringLength(255)]
        public string BlackRedNotationsPreviousDidOrders { get; set; }
        [Column("1")]
        [StringLength(255)]
        public string _1 { get; set; }
        [Column("2")]
        [StringLength(255)]
        public string _2 { get; set; }
        [Column("3")]
        [StringLength(255)]
        public string _3 { get; set; }
    }
}
