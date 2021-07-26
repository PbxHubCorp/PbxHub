using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHub.Common
{
    public class RootPhoneNumber
    {
        public PhoneNumber phoneNumber { get; set; }
        public bool hasRoute { get; set; }
        public string clientName { get; set; }
    }
}