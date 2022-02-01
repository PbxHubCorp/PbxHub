using System.Collections.Generic;
using PbxHub.Common.Users;

namespace PbxHub.Admin.App.Store.Users.Actions
{
    public record UserGetListAction(int ClientId)
    {
        public record Success(List<User> Users);
        public record Failure(string ErrorMessage);
    }
}
