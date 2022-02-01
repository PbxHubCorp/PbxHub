using PbxHub.Common.Users;

namespace PbxHub.Admin.App.Store.Users.Actions
{
    public record UserGetAction(int UserId)
    {
        public record Success(User user);
        public record Failure(string ErrorMessage);
    }
}
