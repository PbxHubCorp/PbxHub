using PbxHubApi.Common.SharedModels;

namespace PbxHubApi.Common.UserModels
{
    public class CallForwarding
    {
        public CallForwarding()
        {
            Enabled = false;
            Destination = new Destination(0, "None", DestinationTypes.Unassigned);
        }

        public bool Enabled { get; set; }
        public Destination Destination { get; set; }

    }
}
