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
    public class UserEditEffect : Effect<UserEditAction>
    {
        private readonly IState<UsersState> _state;
        private readonly IUsersService _usersService;

        public UserEditEffect(IState<UsersState> state, IUsersService usersService)
        {
            _state = state;
            _usersService = usersService;
        }

        public override async Task HandleAsync(UserEditAction action, IDispatcher dispatcher)
        {
            try
            {
                var response = await _usersService.UpdateUserAsync(action.UserId, action.model);
                dispatcher.Dispatch(response.Succeeded
                    ? new UserEditAction.Success(response.Data)
                    : new UserEditAction.Failure(response.Error));
            }
            catch (Exception)
            {
                dispatcher.Dispatch(new UserEditAction.Failure("A server error occurred. Unable to save the User!"));
            }
        }
    }
}