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
    public class ClientCreateEffect : Effect<ClientCreateAction>
    {
        private readonly IState<ClientsState> _state;
        private readonly IClientsService _clientsService;

        public ClientCreateEffect(IState<ClientsState> state, IClientsService clientsService)
        {
            _state = state;
            _clientsService = clientsService;
        }

        public override async Task HandleAsync(ClientCreateAction action, IDispatcher dispatcher)
        {
            try
            {
                var response = await _clientsService.CreateClientAsync(action.Model);
                dispatcher.Dispatch(response.Succeeded
                    ? new ClientCreateAction.Success(response.Data)
                    : new ClientCreateAction.Failure(response.Error));
            }
            catch (Exception)
            {
                dispatcher.Dispatch(new ClientGetListAction.Failure("A server error occurred. Unable to create Client!"));
            }
        }
    }
}
