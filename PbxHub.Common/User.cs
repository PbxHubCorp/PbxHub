using System.Collections.Generic;

namespace PbxHub.Common
{
    public class User
    {
        public int userId { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string email { get; set; }
        public int authLevel { get; set; }
        public string authToken { get; set; }
        public string authExpire { get; set; }
        public int currentClient { get; set; }

        public int extension { get; set; }
        public List<Did> didList { get; set; }
        public List<FollowMe> followMes { get; set; }
        public int ringTime { get; set; }
        public string sipUserName { get; set; }
        public string sipPassword { get; set; }
        public int licenseType { get; set; }
        public bool voiceMail { get; set; }
        public bool followMe { get; set; }
        public bool dndAllowed { get; set; }
        public bool enabled { get; set; }
        public bool recordCalls { get; set; }
    }

    public class Did
    {
        public int phoneNumber { get; set; }
    }

    public class FollowMe
    {
        public string dialString { get; set; }
    }
}
