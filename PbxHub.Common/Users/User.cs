using System;
using System.Collections.Generic;
using PbxHub.Common.CallerIdPools;
using PbxHub.Common.Shared;

namespace PbxHub.Common.Users
{
    public class User
    {
        public int userId { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }        
        public string voiceMailEmail { get; set; }
        public int authLevel { get; set; }
        public int extension { get; set; }
        public List<Did> didList { get; set; }
        public List<FollowMe> followMes { get; set; }        
        public int ringTime { get; set; }
        public string sipUserName { get; set; }
        public string sipPassword { get; set; }
        public LicenseType licenseType { get; set; }
        public bool voiceMail { get; set; }
        public bool followMe { get; set; }
        public bool dndAllowed { get; set; }
        public bool enabled { get; set; }
        public bool recordCalls { get; set; }
        public string portalEmail { get; set; }
        public bool portalLocked { get; set; }
        public long callerId { get; set; }
        public CallerIdPool callerIdPool { get; set; }
        public CallForwarding CallForwarding { get; set; }

        public User()
        {
            Guid g = Guid.NewGuid();
            sipUserName = g.ToString();
            didList = new List<Did>();
            followMes = new List<FollowMe>();
            CallForwarding = new CallForwarding();
        }

        public User Clone()
        {
            return (User)this.MemberwiseClone();
        }

        public LicenseLevel licenseLevel
        {
            get
            {
                if (licenseType != null)
                {
                    return (LicenseLevel)Enum.Parse(typeof(LicenseLevel), licenseType.name);
                }
                else
                {
                    return LicenseLevel.LowLevel;
                }
            }
            set
            {
                if (licenseType is null)
                {
                    licenseType = new LicenseType();
                }

                licenseType.name = Enum.GetName(typeof(LicenseLevel), value);
            }
        }

        public string licenseTypeName
        {
            get
            {
                if (licenseType != null)
                {
                    return licenseType.name;
                }
                return "";
            }
            set
            {
                if (licenseType is null)
                {
                    licenseType = new LicenseType();
                }

                licenseType.name = value;
            }
        }

        public string fullName => firstName + " " + lastName;
        public string didListStr
        {
            get
            {
                if (didList == null || didList.Count == 0)
                {
                    return "N/A";
                }
                else
                {
                    string firstNumber = didList[0].phoneNumber.ToString("+# (###) ###-####");
                    return firstNumber + " (" + didList.Count.ToString() + ")";
                }
            }
        }
        public string followMesStr
        {
            get
            {
                if (followMes == null || followMes.Count == 0)
                {
                    return "N/A";
                }
                else
                {
                    string firstValue = followMes[0].dialString;
                    return firstValue + " (" + followMes.Count.ToString() + ")";
                }
            }
        }
        public string callerIdPoolName
        {
            get
            {
                if (callerIdPool != null)
                {
                    return callerIdPool.poolName;
                }
                return "";
            }
            set
            {
                if (callerIdPool == null)
                {
                    callerIdPool = new CallerIdPool();
                }
                callerIdPool.poolName = value;
            }
        }
    }
}