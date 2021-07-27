using PbxHubApi.Common.Databases.Microsoft.Pbx.Models;

namespace PbxHubApi.Common.Dto
{
    public class FollowMeDto
    {
        public string DialString { get; set; }

        public static FollowMeDto ToDto(FollowMe p) =>
        new FollowMeDto
        {
            DialString = p.DialString
        };

        public static FollowMe FromDto(FollowMeDto p) =>
         new FollowMe
         {
             DialString = p.DialString
         };


    }
}
