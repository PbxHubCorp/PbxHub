using PbxHubApi.Common.Databases.Microsoft.Pbx.Models;

namespace PbxHubApi.Common.Dto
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
