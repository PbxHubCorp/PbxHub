using System;
using System.Threading.Tasks;
using Fluxor;
using PbxHub.Admin.App.Services;

namespace PbxHub.Admin.App.Store.Clients.Effects
{
    public class ClientAddEditEffect : Effect<ClientAddEditAction>
    {
        private readonly IState<ClientsState> _state;
        private readonly IClientsService _clientsService;

        public ClientAddEditEffect(IState<ClientsState> state, IClientsService clientsService)
        {
            _state = state;
            _clientsService = clientsService;
        }

        public override async Task HandleAsync(ClientAddEditAction action, IDispatcher dispatcher)
        {
            try
            {
                var response = await _clientsService.CreateClientAsync(action.Model);

                dispatcher.Dispatch(response.Succeeded
                    ? new ClientAddEditAction.Success()
                    : new ClientAddEditAction.Failure(response.Error));
            }
            catch (Exception ex)
            {
                dispatcher.Dispatch(new ClientAddEditAction.Failure(ex.Message));
            }
        }
    }

    public class ClientAddEditSuccessEffect : Effect<ClientAddEditAction.Success>
    {
        private readonly IState<ClientsState> _state;

        public ClientAddEditSuccessEffect(IState<ClientsState> state)
        {
            _state = state;
        }

        public override Task HandleAsync(ClientAddEditAction.Success action, IDispatcher dispatcher)
        {
            dispatcher.Dispatch(new ClientsGetListAction(_state.Value.ClientId));
            return Task.CompletedTask;
        }
    }
}
