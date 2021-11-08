using System.Collections.Generic;
using PbxHub.Common.Shared;

namespace PbxHub.Common.CallFlows
{
    public class CallFlow
    {
        public int id { get; set; }
        public string name { get; set; }
        public List<Step> steps { get; set; }
        public List<Extension> extensions { get; set; }
        public int clientId { get; set; }
        public PbxTimeZone timeZone { get; set; }

        public int extensionsCount
        {
            get
            {
                return extensions.Count;
            }
        }

        public int stepsCount
        {
            get
            {
                return steps.Count;
            }
        }

        public string timeZoneName
        {
            get
            {
                if (timeZone == null)
                {
                    return "";
                }
                return timeZone.standardName;
            }
            set
            {
                if (timeZone == null)
                {
                    timeZone = new PbxTimeZone();
                }
                timeZone.standardName = value;
            }
        }
    }
}