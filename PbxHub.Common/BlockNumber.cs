using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHub.Common
{
    public enum BlockDirection
    {
        Inbound = 1,
        Outbound,
        Both
    }

    public class BlockNumber
    {
        public int id { get; set; }
        public DateTime entryDate { get; set; }
        public long phoneNumber { get; set; }
        public int clientId { get; set; }
        public BlockDirection direction { get; set; }
        public DateTime? expiration { get; set; }
        public string description { get; set; }
        public int userId { get; set; }
    }
}
