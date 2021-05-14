using System;

namespace PbxHub.Common
{
    public class PhoneNumber
    {
        public int numberId { get; set; }
        public long phoneNumber { get; set; }
        public Nullable <long> callerId { get; set; }
        public string entryDate { get; set; }
        public int userId { get; set; }
        public Nullable <int> dialPlanId { get; set; }
        public Nullable <int> numberPoolNameId { get; set; }
        public string lastUsedInPoolDateTime { get; set; }
        public string description { get; set; }        
    }
}
