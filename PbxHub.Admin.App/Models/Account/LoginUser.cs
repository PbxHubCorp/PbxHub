using System.ComponentModel.DataAnnotations;


namespace PbxHub.Admin.App.Models.Account
{
    public class LoginUser
    {
        [Required]
        public string email { get; set; }

        [Required]
        public string password { get; set; }
    }
}
