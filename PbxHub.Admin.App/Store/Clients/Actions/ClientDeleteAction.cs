namespace PbxHub.Admin.App.Store.Clients.Actions
{
    public record ClientDeleteAction(int ClientId)
    {
        public record Success(int clientId);
        public record Failure(string ErrorMessage);
    }
}
