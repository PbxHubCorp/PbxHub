namespace PbxHub.Admin.App.Store.Users.Actions
{
    public record UserDeleteAction(int UserId)
    {
        public record Success(int userId);
        public record Failure(string ErrorMessage);
    }
}
