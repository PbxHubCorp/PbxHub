using PbxHubApi.Common.SharedModels;

namespace PbxHubApi.Common.UserModels
{
    public class CallForwarding
    {
        public CallForwarding()
        {
            CallForwardingEnabled = false;
            Destination = new Destination(0, "None", DestinationTypes.Unassigned);
        }

        public bool CallForwardingEnabled { get; set; }
        public Destination Destination { get; set; }

    }
}
