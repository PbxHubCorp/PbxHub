using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fluxor;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Store.Users.Actions;

namespace PbxHub.Admin.App.Store.Users.Effects
{
    public class UserGetListEffect : Effect<UserGetListAction>
    {
        private readonly IClientsService _clientsService;

        public UserGetListEffect(IClientsService clientsService)
        {
            _clientsService = clientsService;
        }

        public override async Task HandleAsync(UserGetListAction action, IDispatcher dispatcher)
        {
            try
            {
                var response = await _clientsService.GetUsersAsync(action.ClientId);
                dispatcher.Dispatch(response.Succeeded
                    ? new UserGetListAction.Success(response.Data)
                    : new UserGetListAction.Failure(response.Error));
            }
            catch (Exception)
            {
                dispatcher.Dispatch(new UserGetListAction.Failure("A server error occurred. Unable to get Users!"));
            }
        }
    }
}
