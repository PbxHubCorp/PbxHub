using System;

namespace PbxHubApi.Common.SoundModels
{
    public enum GreetingType
    {
        OpenGreeting = 1,
        ClosedGreeting
    }

    public class GreetingSound
    {
        public Guid SoundId { get; set; }
        public string SoundFile { get; set; }
    }
}
