using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHubApi.Common.UserModels
{
    public class DirectoryUser
    {
        public int UserId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public int Extension { get; set; }

        public State State { get; set; }
    }
    
    public enum State
    {
        Offline = 0,
        Idle,
        Talk,
        Wrap,
        Dnd,
        NotExist,
        Ringing
    }
}
