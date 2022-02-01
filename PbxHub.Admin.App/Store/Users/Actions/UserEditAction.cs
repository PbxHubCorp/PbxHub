using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PbxHub.Common.Users;

namespace PbxHub.Admin.App.Store.Users.Actions
{
    public record UserEditAction(int UserId, User model)
    {
        public record Success(User model);
        public record Failure(string ErrorMessage);
    }
}
