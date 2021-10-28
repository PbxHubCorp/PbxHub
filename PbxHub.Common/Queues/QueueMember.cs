namespace PbxHub.Common.Queues
{
    public class QueueMember
    {
        public int queueMemberId { get; set; }
        public int queueId { get; set; }
        public int userId { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public int extension { get; set; }
        public int callCount { get; set; }
        public int priority { get; set; }
        public int maxCallsPerDay { get; set; }
        public string fullName => firstName + " " + lastName;
    }
}