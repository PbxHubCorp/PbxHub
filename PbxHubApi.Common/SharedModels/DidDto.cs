using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Common.SharedModels
{
    public class DidDto
    {
        public long PhoneNumber { get; set; }

        public static DidDto DidToDto(NumberPool p) =>
            new DidDto
            {
                PhoneNumber = p.PhoneNumber
            };

        public static NumberPool DtoDid(DidDto p) =>
            new NumberPool
            {
                PhoneNumber = p.PhoneNumber
            };
    }
}
