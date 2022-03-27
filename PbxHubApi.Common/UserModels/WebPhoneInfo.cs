using System;

namespace PbxHubApi.Common.UserModels
{
    public class WebPhoneInfo
    {
        public Guid SipUserName { get; set; }
        public string SipPassword { get; set; }
        public string SipServer { get; set; }
        public string SipPort { get; set; }
        public string UserAgent { get; set; }
        public string PhoneApi { get; set; }
        public bool AllowRegistration { get; set; }
        public string RegisteredIp { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Extension { get; set; }
        public int UserId { get; set; }
        public Guid ClientId { get; set; }
    }
}
