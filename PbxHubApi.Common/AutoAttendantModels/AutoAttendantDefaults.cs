using PbxHubApi.Common.SoundModels;

namespace PbxHubApi.Common.AutoAttendantModels
{
    public class AutoAttendantDefaults
    {
        public string OpenTtsGreetingText { get; set; }
        public string ClosedTtsGreetingText { get; set; }
        public GreetingSound OpenGreetingSound { get; set; }
        public GreetingSound ClosedGreetingSound { get; set; }
    }
}