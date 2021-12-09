using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHub.Common.Reporting
{
    public class FilterMode
    {
        public bool userSelect { get; set; }
        public bool queueSelect { get; set; }
    }

    public class StateFilter
    {
        public bool dndTime { get; set; }
        public bool talkTime { get; set; }
        public bool idleTime { get; set; }
        public bool wrapTime { get; set; }
    }

    public class CallCountFilter
    {
        public bool missed { get; set; }
        public bool answered { get; set; }
        public bool dialed { get; set; }
    }

    public class CallCountState
    {
        public bool queue { get; set; }
        public bool direct { get; set; }
        public bool internalState { get; set; }
        public bool dialer { get; set; }
        public bool overallTotal { get; set; }
        public bool includedTotal { get; set; }
    }


    public class UserStateFilter
    {
        public int stateId { get; set; }
        public FilterMode filterMode { get; set; }
        public StateFilter states { get; set; }
        public CallCountFilter callCounts { get; set; }
        public CallCountState missedCallCount { get; set; }
        public CallCountState answeredCallCount { get; set; }
        public List<int> userIds { get; set; }
        public List<int> queueIds { get; set; }
        public List<int> numberIds { get; set; }
        public List<int> callerIds { get; set; }
        public int clientId { get; set; }
    }
}
