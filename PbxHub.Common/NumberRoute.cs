using System;

namespace PbxHub.Common
{
    public class NumberRoute
    {
        public int numberRouteId { get; set; }
        public long phoneNumber { get; set; }
        public Nullable <long> callerId { get; set; }
        public Destination destination { get; set; }
        public UserLite userFirst { get; set; }
        public Nullable <int> clientId { get; set; }
        public string assignDate { get; set; }
        public CallerIdPool callerIdPool { get; set; }
        public string lastUsedInPoolDateTime { get; set; }
        public string description { get; set; }

        public string userFullName
        {
            get
            {
                if (userFirst != null)
                {
                    return userFirst.firstName + " " + userFirst.lastName;
                }
                else
                {
                    return null;
                }
            }
            set
            {
                if (userFirst == null)
                {
                    userFirst = new UserLite();
                }
                string[] names = value.Split(" ");
                userFirst.firstName = names[0] != null ? names[0] : null;
                userFirst.lastName = names[1] != null ? names[1] : null;
            }
        }
        public DestinationType destinationType
        {
            get
            {
                if (destination != null)
                {
                    return destination.type;
                }
                else
                {
                    return new DestinationType();
                }
            }
            set
            {
                if (destination == null)
                {
                    destination = new Destination();
                }
                destination.type = value;
            }
        }
        public string destinationName
        {
            get
            {
                if (destination != null)
                {
                    return destination.name;
                }
                else
                {
                    return null;
                }
            }
            set
            {
                if (destination == null)
                {
                    destination = new Destination();
                }
                destination.name = value;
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
                else
                {
                    return null;
                }
            }
            set
            {
                if (callerIdPool == null)
                {
                    callerIdPool = new CallerIdPool();
                }
                callerIdPool.poolId = 1;
                callerIdPool.poolName = value;
            }
        }
    }
}
