using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fluxor;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Store.Clients.Actions;

namespace PbxHub.Admin.App.Store.Clients.Effects
{
    public class ClientDeleteEffect : Effect<ClientDeleteAction>
    {
        private readonly IState<ClientsState> _state;
        private readonly IClientsService _clientService;

        public ClientDeleteEffect(IState<ClientsState> state, IClientsService clientService)
        {
            _state = state;
            _clientService = clientService;
        }

        public override async Task HandleAsync(ClientDeleteAction action, IDispatcher dispatcher)
        {
            try
            {
                await _clientService.DeleteClientAsync(action.ClientId);
                dispatcher.Dispatch(new ClientDeleteAction.Success(action.ClientId));
            }
            catch (Exception)
            {
                dispatcher.Dispatch(new ClientGetListAction.Failure("A server error occurred. Unable to delete Client!"));
            }
        }
    }
}
