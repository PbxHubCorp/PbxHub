using System;
using PbxHub.Common.CallerIdPools;
using PbxHub.Common.Shared;
using PbxHub.Common.Users;

namespace PbxHub.Common.NumberRoutes
{
    public class NumberRoute
    {
        public int numberRouteId { get; set; }
        public long phoneNumber { get; set; }
        public Nullable<long> callerId { get; set; }
        public Destination destination { get; set; }
        public UserLite userFirst { get; set; }
        public Nullable<int> clientId { get; set; }
        public string assignDate { get; set; }
        public CallerIdPool callerIdPool { get; set; }
        public string lastUsedInPoolDateTime { get; set; }
        public string description { get; set; }

        public string userFirstName
        {
            get
            {
                if (userFirst != null)
                {
                    if (userFirst.firstName == null && userFirst.lastName == null)
                    {
                        return "None";
                    }
                    return userFirst.firstName + " " + userFirst.lastName;
                }
                return "None";
            }
            set
            {
                if (userFirst == null)
                {
                    userFirst = new UserLite();
                }
                if (value == "None")
                {
                    userFirst.id = 0;
                    userFirst.firstName = null;
                    userFirst.lastName = null;
                }
                else
                {
                    string[] names = value.Split(" ");
                    userFirst.firstName = names.Length > 0 ? names[0] : null;
                    userFirst.lastName = names.Length > 1 ? names[1] : null;
                }
            }
        }
        public string destinationTypeName
        {
            get
            {
                if (destination != null && destination.type != null)
                {
                    return destination.type.name;
                }
                else
                {
                    return "";
                }
            }
            set
            {
                if (destination == null)
                {
                    destination = new Destination();
                }
                if (destination.type == null)
                {
                    destination.type = new DestinationType();
                }

                destination.type.name = value;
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
                    return "";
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
                    return "";
                }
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