using PbxHub.Common.Clients;

namespace PbxHub.Admin.App.Store.Clients.Actions
{
    public record ClientCreateAction(Client Model)
    {
        public record Success(Client client);
        public record Failure(string ErrorMessage);
    }
}
