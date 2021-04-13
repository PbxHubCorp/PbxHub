using System.ComponentModel.DataAnnotations;
using PbxHub.Common;

namespace PbxHub.Admin.App.Models.Account
{
    public class EditUser
    {
        [Required]
        public string firstName { get; set; }
        [Required]
        public string lastName { get; set; }
        [Required]
        public string email { get; set; }
        [Required]
        public string password { get; set; }
        [Required]
        public int authLevel { get; set; }
        [Required]
        public int currentClient { get; set; }

        public EditUser() { }

        public EditUser(User user)
        {
            firstName = user.firstName;
            lastName = user.lastName;
            email = user.email;
            authLevel = user.authLevel;
            currentClient = user.currentClient;
        }
    }
}
