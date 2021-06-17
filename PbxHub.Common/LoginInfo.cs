using System.ComponentModel.DataAnnotations;

namespace PbxHub.Common
{
    public class LoginInfo
    {
        [Required(ErrorMessage = "User email is required!")]
        [EmailAddress]
        public string email { get; set; }
        [Required(ErrorMessage = "The password is required!")]
        public string password { get; set; }
        public string newPassword { get; set; }        
    }
}
