using PbxHub.Common.Users;

namespace PbxHub.Admin.App.Store.Users.Actions
{
    public record UserCreateAction(int clientId, User model)
    {
        public record Success(User user);
        public record Failure(string ErrorMessage);
    }
}
