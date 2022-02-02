using System;
using System.Threading.Tasks;
using Fluxor;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Store.Clients.Actions;

namespace PbxHub.Admin.App.Store.Clients.Effects
{
    public class ClientDeleteEffect : Effect<ClientDeleteAction>
    {
        private readonly IClientsService _clientService;

        public ClientDeleteEffect(IClientsService clientsService)
        {
            _clientService = clientsService;
        }

        public override async Task HandleAsync(ClientDeleteAction action, IDispatcher dispatcher)
        {
            try
            {
                var response = await _clientService.DeleteClientAsync(action.ClientId);
                dispatcher.Dispatch(response.Succeeded
                    ? new ClientDeleteAction.Success(action.ClientId)
                    : new ClientDeleteAction.Failure(response.Error));
            }
            catch (Exception)
            {
                dispatcher.Dispatch(new ClientDeleteAction.Failure("A server error occurred. Unable to delete Client!"));
            }
        }
    }
}
