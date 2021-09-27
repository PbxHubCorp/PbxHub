namespace PbxHub.Common
{
    public enum GreetingType
    {
        OpenGreeting = 1,
        ClosedGreeting
    }

    public class GreetingSound
    {
        public string soundId { get; set; }
        public string soundFile { get; set; }
    }
}
