using PbxHubApi.Common.SoundModels;

namespace PbxHubApi.Common.AutoAttendantModels
{
    public class AutoAttendantGreetingSound
    {
        public GreetingSound OpenGreetingSound { get; set; }
        public GreetingSound ClosedGreetingSound { get; set; }
    }
}