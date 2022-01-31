using System;
using System.Threading.Tasks;
using Fluxor;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Store.CallerIdPools.Actions;

namespace PbxHub.Admin.App.Store.CallerIdPools.Effects
{
    public class CallerIdPoolGetListEffect : Effect<CallerIdPoolGetListAction>
    {
        private readonly IClientsService _clientsService;

        public CallerIdPoolGetListEffect(IClientsService clientsService)
        {
            _clientsService = clientsService;
        }

        public override async Task HandleAsync(CallerIdPoolGetListAction action, IDispatcher dispatcher)
        {
            try
            {
                var response = await _clientsService.GetCallerIdPoolsAsync(action.ClientId);
                dispatcher.Dispatch(response.Succeeded
                    ? new CallerIdPoolGetListAction.Success(response.Data)
                    : new CallerIdPoolGetListAction.Failure(response.Error));
            }
            catch(Exception)
            {
                dispatcher.Dispatch(new CallerIdPoolGetListAction.Failure("A server error occurred. Unable to get CallerIdPools!"));
            }
        }
    }
}
