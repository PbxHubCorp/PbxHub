using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHub.Common.VoiceMails
{
    public class VoiceMail
    {
        public int id { get; set; }
        public Guid userKey { get; set; }
        public Guid clientKey { get; set; }
        public string entryDate { get; set; }
        public string callInfo { get; set; }
        public string lastAccessDate { get; set; }
        public string expirationDate { get; set; }
        public bool played { get; set; }
        public bool emailed { get; set; }
        public int soundLength { get; set; }
        public Guid soundKey { get; set; }
    }
}
