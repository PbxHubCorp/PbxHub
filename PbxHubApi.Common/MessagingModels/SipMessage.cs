using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHubApi.Common.MessagingModels
{
    public  class SipMessage
    {
        public bool Sent { get; set; }
        public string Body { get; set; }
        public DateTime EntryDate { get; set; }
        public int MessageId { get; set; }
    }
}
