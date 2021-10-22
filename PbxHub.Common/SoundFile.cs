using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHub.Common
{
    public class SoundFile
    {
        public int id { get; set; }
        public string soundId { get; set; }
        public string soundFile { get; set; }
        public int clientId { get; set; }
        public bool playStatus { get; set; }
    }
}
