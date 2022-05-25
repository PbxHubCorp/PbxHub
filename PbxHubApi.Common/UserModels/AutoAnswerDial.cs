using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHubApi.Common.UserModels
{
    public  class AutoAnswerDial
    {
        public Guid UserKey { get; set; }
        public string DialString { get; set; }
        public Dictionary<string, string> SessionVariables { get; set; }
    }
}
