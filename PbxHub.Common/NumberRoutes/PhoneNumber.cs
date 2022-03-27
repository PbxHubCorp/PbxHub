using System;

namespace PbxHub.Common.NumberRoutes
{
    public class PhoneNumber : IEquatable<PhoneNumber>
    {
        public int id { get; set; }
        public int clientId { get; set; }
        public string entryDate { get; set; }
        public long phoneNumber1 { get; set; }
        public bool archive { get; set; }

        public bool Equals(PhoneNumber other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return id == other.id && clientId == other.clientId && phoneNumber1 == other.phoneNumber1;
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((PhoneNumber)obj);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(id, clientId, phoneNumber1);
        }
    }
}