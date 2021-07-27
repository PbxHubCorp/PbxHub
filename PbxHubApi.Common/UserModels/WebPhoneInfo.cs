using System;
using System.Collections.Generic;
using System.Text;

namespace PbxHubApi.Common.UserModels
{
    public class WebPhoneInfo
    {
        public Guid SipUserName { get; set; }
        public string sippassword { get; set; }
        public string SipServer { get; set; }
        public string PhoneApi { get; set; }
        public bool AllowRegistration { get; set; }
        public string RegisteredIp { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Extension { get; set; }
        public int UserId { get; set; }

    }
}
