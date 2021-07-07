using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHub.Common
{
    public class Step
    {
        public int id { get; set; }
        public Extension stepExtension { get; set; }
        public int stepNumber { get; set; }
        public CallFlowApplication application { get; set; }
        public string applicationName { get; set; }
        public Destination destination { get; set; }
        public OpenHours timeCheckHours { get; set; }
        public Extension timeCheckExtension { get; set; }
        public string description { get; set; }

        public string stepExtensionName
        {
            get
            {
                if (stepExtension != null)
                {
                    return stepExtension.name;
                }
                return null;
            }
            set
            {
                if (stepExtension == null)
                {
                    stepExtension = new Extension();
                }
                stepExtension.name = value;
            }
        }

        public string timeCheckExtensionName
        {
            get
            {
                if (timeCheckExtension != null)
                {
                    return timeCheckExtension.name;
                }
                return null;
            }
            set
            {
                if (timeCheckExtension == null)
                {
                    timeCheckExtension = new Extension();
                }
                timeCheckExtension.name = value;
            }
        }

        public string destinationName
        {
            get
            {
                if (destination != null)
                {
                    return destination.name;
                }
                return null;
            }
            set
            {
                if (destination == null)
                {
                    destination = new Destination();
                }
                destination.name = value;
            }
        }

        public string destinationTypeName
        {
            get
            {
                if (destination != null && destination.type != null)
                {
                    return destination.type.name;
                }
                return "";
            }
            set
            {
                if (destination == null)
                {
                    destination = new Destination();
                }
                if (destination.type == null)
                {
                    destination.type = new DestinationType();
                }
                destination.type.name = value;
            }
        }
    }
}
