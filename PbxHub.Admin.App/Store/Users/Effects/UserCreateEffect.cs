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
    public class UserCreateEffect : Effect<UserCreateAction>
    {
        private readonly IUsersService _usersService;

        public UserCreateEffect(IUsersService usersService)
        {
            _usersService = usersService;
        }

        public override async Task HandleAsync(UserCreateAction action, IDispatcher dispatcher)
        {
            try
            {
                var response = await _usersService.CreateUserAsync(action.clientId, action.model);
                dispatcher.Dispatch(response.Succeeded
                    ? new UserCreateAction.Success(response.Data)
                    : new UserCreateAction.Failure(response.Error));
            }
            catch (Exception)
            {
                dispatcher.Dispatch(new UserCreateAction.Failure("A server error occurred. Unable to create User!"));
            }
        }
    }
}
