using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHub.Common
{
    public class WebPhoneInfo
    {
        public string sipUserName { get; set; }
        public string sippassword { get; set; }
        public string sipServer { get; set; }
        public string phoneApi { get; set; }
        public bool allowRegistration { get; set; }
        public string registeredIp { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public int extension { get; set; }
        public int userId { get; set; }
    }
}
