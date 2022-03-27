using System;

namespace PbxHubApi.Common.CallBlockingModels
{
    public enum BlockDirection
    {
        Inbound = 1,
        Outboud,
        Both
    }

    public class BlockNumber
    {
        public int Id { get; set; }
        public DateTime EntryDate { get; set; }
        public long PhoneNumber { get; set; }
        public int ClientId { get; set; }
        public BlockDirection Direction { get; set; }
        public DateTime? Expiration { get; set; }
        public string Description { get; set; }
        public int? UserId { get; set; }
    }
}
