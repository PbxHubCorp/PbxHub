using System.ComponentModel.DataAnnotations;

namespace PbxHub.Common
{
    public class Routing
    {
        public int routingId { get; set; }
        public string digit { get; set; }
        public string destinationType { get; set; }
        public string destination { get; set; }
    }
    public class Attendant
    {
        public int attendantId { get; set; }
        public string attendantName { get; set; }
        public bool ttsForGreeting { get; set; }
        public string openGreeting { get; set; }
        public string closedGreeting { get; set; }
        public string did { get; set; }
        public bool timeBased { get; set; }
        public Routing[] routings { get; set; }
    }
}