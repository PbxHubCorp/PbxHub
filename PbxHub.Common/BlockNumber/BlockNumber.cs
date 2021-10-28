using System;

namespace PbxHub.Common.BlockNumber
{
    public enum BlockDirection
    {
        Inbound = 1,
        Outbound,
        Both
    }

    public class BlockNumber
    {
        public int id { get; set; }
        public string entryDate { get; set; }
        public long phoneNumber { get; set; }
        public int clientId { get; set; }
        public BlockDirection direction { get; set; }
        public string expiration { get; set; }
        public string description { get; set; }
        public int userId { get; set; }

        public string directionName
        {
            get 
            {
                return direction.ToString();
            }
            set
            {
                direction = (BlockDirection)Enum.Parse(typeof(BlockDirection), value);
            }
        }

        public DateTime expirationDate
        {
            get
            {
                DateTime exp;
                DateTime.TryParse(expiration, out exp);
                return exp;
            }
        }
    }
}
