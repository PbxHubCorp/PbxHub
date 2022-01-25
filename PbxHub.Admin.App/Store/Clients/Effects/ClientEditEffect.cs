using System;
using System.Threading.Tasks;
using Fluxor;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Store.Clients.Actions;

namespace PbxHub.Admin.App.Store.Clients.Effects
{
    public class ClientEditEffect : Effect<ClientEditAction>
    {
        private readonly IState<ClientsState> _state;
        private readonly IClientsService _clientsService;

        public ClientEditEffect(IState<ClientsState> state, IClientsService clientsService)
        {
            _state = state;
            _clientsService = clientsService;
        }

        public override async Task HandleAsync(ClientEditAction action, IDispatcher dispatcher)
        {
            try
            {
                var response = await _clientsService.UpdateClientAsync(action.ClientId, action.Model);
                dispatcher.Dispatch(response.Succeeded
                    ? new ClientEditAction.Success(response.Data)
                    : new ClientEditAction.Failure(response.Error));
            }
            catch (Exception)
            {
                dispatcher.Dispatch(new ClientGetListAction.Failure("A server error occurred. Unable to save the Client!"));
            }
        }
    }
}
