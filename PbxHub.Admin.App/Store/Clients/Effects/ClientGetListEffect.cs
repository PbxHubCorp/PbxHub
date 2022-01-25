using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fluxor;
using PbxHub.Admin.App.Extensions;
using PbxHub.Admin.App.Helpers;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Store.Clients.Actions;

namespace PbxHub.Admin.App.Store.Clients.Effects
{
    public class ClientGetListEffect : Effect<ClientGetListAction>
    {
        private readonly IClientsService _clientsService;

        public ClientGetListEffect(IClientsService clientsService)
        {
            _clientsService = clientsService;
        }

        public override async Task HandleAsync(ClientGetListAction action, IDispatcher dispatcher)
        {
            try
            {
                var response = await _clientsService.GetClientsAsync(action.ClientId);
                dispatcher.Dispatch(response.Succeeded
                    ? new ClientGetListAction.Success(response.Data)
                    : new ClientGetListAction.Failure(response.Error));
            }
            catch (Exception)
            {
                dispatcher.Dispatch(new ClientGetListAction.Failure("A server error occurred. Unable to get Clients!"));
            }
        }
    }
}
