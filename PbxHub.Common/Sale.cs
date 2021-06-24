using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHub.Common
{
    public class Sale
    {
        public int id { get; set; }
        public int step { get; set; }
        public string application { get; set; }
        public string extension { get; set; }
        public string destination { get; set; }
        public string description { get; set; }
    }
}
