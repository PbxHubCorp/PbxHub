using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fluxor;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Store.Users.Actions;
using PbxHub.Common.Users;

namespace PbxHub.Admin.App.Store.Users.Effects
{
    public class UserGetEffect : Effect<UserGetAction>
    {
        private readonly IUsersService _usersService;

        public UserGetEffect(IUsersService usersService)
        {
            _usersService = usersService;
        }

        public override async Task HandleAsync(UserGetAction action, IDispatcher dispatcher)
        {
            try
            {
                if (action.UserId == 0)
                {
                    dispatcher.Dispatch(new UserGetAction.Success(new User()));
                }
                else
                {
                    var response = await _usersService.GetUserAsync(action.UserId);
                    dispatcher.Dispatch(response.Succeeded
                        ? new UserGetAction.Success(response.Data)
                        : new UserGetAction.Failure(response.Error));
                }                
            }
            catch (Exception)
            {
                dispatcher.Dispatch(new UserGetAction.Failure("A server error occurred. Unable to get User!"));
            }
        }
    }
}
