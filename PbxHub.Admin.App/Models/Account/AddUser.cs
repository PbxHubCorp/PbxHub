using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHub.Admin.App.Models.Account
{
    public class AddUser
    {
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public int authLevel { get; set; }
        public int currentClient { get; set; }
    }
}
