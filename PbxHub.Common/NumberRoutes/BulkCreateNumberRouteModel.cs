using System.Collections.Generic;
using PbxHub.Common.CallerIdPools;
using PbxHub.Common.Shared;
using PbxHub.Common.Users;

namespace PbxHub.Common.NumberRoutes
{
    public class BulkCreateNumberRouteModel
    {
        public BulkCreateNumberRouteModel()
        {
            PhoneNumbers = new List<long>();
            Destination = new Destination();
            UserFirst = new UserLite();
            CallerIdPool = new CallerIdPool();
        }
        
        public List<long> PhoneNumbers { get; set; }
        public long? CallerId { get; set; }
        public Destination Destination { get; set; }
        public UserLite UserFirst { get; set; }
        public int? ClientId { get; set; }
        public string AssignDate { get; set; }
        public CallerIdPool CallerIdPool { get; set; }
        public string LastUsedInPoolDateTime { get; set; }
        public string Description { get; set; }
        
        public string UserFirstName
        {
            get
            {
                if (UserFirst == null) return "None";
                if (UserFirst.firstName == null && UserFirst.lastName == null)
                {
                    return "None";
                }
                return UserFirst.firstName + " " + UserFirst.lastName;
            }
            set
            {
                UserFirst ??= new UserLite();
                if (value == "None")
                {
                    UserFirst.id = 0;
                    UserFirst.firstName = null;
                    UserFirst.lastName = null;
                }
                else
                {
                    var names = value.Split(" ");
                    UserFirst.firstName = names.Length > 0 ? names[0] : null;
                    UserFirst.lastName = names.Length > 1 ? names[1] : null;
                }
            }
        }
        public string DestinationTypeName
        {
            get => Destination?.type != null ? Destination.type.name : string.Empty;
            set
            {
                Destination ??= new Destination();
                Destination.type ??= new DestinationType();

                Destination.type.name = value;
            }
        }
        public string DestinationName
        {
            get => Destination != null ? Destination.name : string.Empty;
            set
            {
                Destination ??= new Destination();
                Destination.name = value;
            }
        }
        public string CallerIdPoolName
        {
            get => CallerIdPool != null ? CallerIdPool.poolName : string.Empty;
            set
            {
                CallerIdPool ??= new CallerIdPool();
                CallerIdPool.poolName = value;
            }
        }
    }
}