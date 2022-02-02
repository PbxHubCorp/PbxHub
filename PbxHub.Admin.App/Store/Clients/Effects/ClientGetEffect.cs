using System;
using System.Threading.Tasks;
using Fluxor;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Store.Clients.Actions;
using PbxHub.Common.Clients;

namespace PbxHub.Admin.App.Store.Clients.Effects
{
    public class ClientGetEffect : Effect<ClientGetAction>
    {
        private readonly IState<ClientsState> _state;
        private readonly IClientsService _clientsService;

        public ClientGetEffect(IState<ClientsState> state, IClientsService clientsService)
        {
            _state = state;
            _clientsService = clientsService;
        }

        public override async Task HandleAsync(ClientGetAction action, IDispatcher dispatcher)
        {
            try
            {
                if (action.ClientId == 0)
                {
                    dispatcher.Dispatch(new ClientGetAction.Success(new Client()));
                }
                else
                {
                    var response = await _clientsService.GetClientAsync(action.ClientId);
                    dispatcher.Dispatch(response.Succeeded
                        ? new ClientGetAction.Success(response.Data)
                        : new ClientGetAction.Failure(response.Error));
                }
                
            }
            catch (Exception)
            {
                dispatcher.Dispatch(new ClientGetAction.Failure("A server error occurred. Unable to get Client with id!"));
            }
        }
    }
}
