using System.ComponentModel.DataAnnotations;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Common.AuthModels
{
    public class AuthLevelDto
    {
        public int AuthLevel1 { get; set; }
        [Required]
        [StringLength(50)]
        public string Description { get; set; }

        public static AuthLevelDto ToDto(AuthLevel l) =>
            new AuthLevelDto
            {
                AuthLevel1 = l.AuthLevel1,
                Description = l.Description
            };

        public static AuthLevel FromDto(AuthLevelDto l) =>
            new AuthLevel
            {
                AuthLevel1 = l.AuthLevel1,
                Description = l.Description
            };
    }
}
