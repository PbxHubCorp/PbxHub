using System.Collections.Generic;

namespace PbxHub.Admin.App.Models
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
        public List<DidList> didList { get; set; }
        public List<FollowMes> followMes { get; set; }       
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

    public class DidList
    {
        public int phoneNumber { get; set; }
    }

    public class FollowMes
    {
        public string dialString { get; set; }
    }
}
