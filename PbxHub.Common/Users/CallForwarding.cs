using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHub.Common.Users
{
    public class CallForwarding
    {
        public bool CallForwardingEnabled { get; set; }
        public CallForwadingType Type { get; set; }
        public int CallForwardDestinationId { get; set; }
        public string CallForwardDestinationName { get; set; }

        public static CallForwarding ToDto(int id, string name, CallForwadingType type, bool enabled) =>
            new CallForwarding
            {
                CallForwardingEnabled = enabled,
                Type = type,
                CallForwardDestinationId = id,
                CallForwardDestinationName = name,
            };

        public enum CallForwadingType
        {
            AutoAttendant = 1,
            CallFlow = 2,
            User = 3
        }
    }
}
