using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHub.Common
{
    public class CallFlow
    {
        public int id { get; set; }
        public string name { get; set; }
        public int extensions { get; set; }
        public string description { get; set; }
        public bool inbound { get; set; }
    }
}
