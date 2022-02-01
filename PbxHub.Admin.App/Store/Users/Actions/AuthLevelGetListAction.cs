using System.Collections.Generic;
using PbxHub.Common.Auth;

namespace PbxHub.Admin.App.Store.Users.Actions
{
    public record AuthLevelGetListAction()
    {
        public record Success(List<AuthLevel> AuthLevels);
        public record Failure(string ErrorMessage);
    }
}
