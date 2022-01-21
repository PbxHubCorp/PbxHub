using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fluxor;
using PbxHub.Admin.App.Extensions;
using PbxHub.Admin.App.Helpers;
using PbxHub.Admin.App.Services;

namespace PbxHub.Admin.App.Store.Clients.Effects
{
    public class ClientsGetListEffect : Effect<ClientsGetListAction>
    {
        private readonly IClientsService _clientsService;

        public ClientsGetListEffect(IClientsService clientsService)
        {
            _clientsService = clientsService;
        }

        public override async Task HandleAsync(ClientsGetListAction action, IDispatcher dispatcher)
        {
            try
            {
                var response = await _clientsService.GetClientsAsync(action.ClientId);
                dispatcher.Dispatch(new ClientsGetListAction.Success(response.UnWrap()));
            }
            catch (Exception ex)
            {
                dispatcher.Dispatch(new NotificationsAction.Add(ex.Message, NotificationType.Error));
                dispatcher.Dispatch(new ClientsGetListAction.Failure(ex.Message));
            }
        }
    }
}
