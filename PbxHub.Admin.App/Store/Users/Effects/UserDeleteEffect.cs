using System;
using System.Threading.Tasks;
using Fluxor;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Store.Users.Actions;

namespace PbxHub.Admin.App.Store.Users.Effects
{
    public class UserDeleteEffect : Effect<UserDeleteAction>
    {
        private readonly IUsersService _usersService;

        public UserDeleteEffect(IUsersService usersService)
        {
            _usersService = usersService;
        }

        public override async Task HandleAsync(UserDeleteAction action, IDispatcher dispatcher)
        {
            try
            {
                var response = await _usersService.DeleteUserAsync(action.UserId);
                dispatcher.Dispatch(response.Succeeded
                    ? new UserDeleteAction.Success(action.UserId)
                    : new UserDeleteAction.Failure(response.Error));
            }
            catch (Exception)
            {
                dispatcher.Dispatch(new UserDeleteAction.Failure("A server error occurred. Unable to delete User!"));
            }
        }
    }
}
