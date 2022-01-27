using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PbxHub.Common.Users;

namespace PbxHub.Admin.App.Store.Users.Actions
{
    public record UserGetListAction(int ClientId)
    {
        public record Success(List<User> Users);
        public record Failure(string ErrorMessage);
    }
}
