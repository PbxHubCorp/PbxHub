using PbxHub.Common.Sounds;

namespace PbxHub.Common.AutoAttendant
{
    public class DigitRoute
    {
        public string digit { get; set; }
        public int extensionLineNum { get; set; }
        public int applicationId { get; set; }
        public string destinationType { get; set; }
        public string destinationName { get; set; }
        public int destinationId { get; set; }
        public bool TtsEnabled { get; set; }
        public string transferMessage { get; set; }
        public GreetingSound TransferSound { get; set; }
    }
}