using System;

namespace PbxHubApi.Common.PbxControlModels
{
    public  class InsertOutboundDialPlanPhoneNumbers
    {
        public Guid ClientID { get; set; }
        public DateTime StartTime { get; set; }
        public int CallsPerMinute { get; set; }
        public int OutboundDialPlanID { get; set; }
        public string[] PhoneNumbers { get; set; }
        public string[] MiscInfo { get; set; }
    }
}
