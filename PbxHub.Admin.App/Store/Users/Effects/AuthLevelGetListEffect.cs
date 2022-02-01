using System;
using System.Linq;
using System.Threading.Tasks;
using Fluxor;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Store.Users.Actions;

namespace PbxHub.Admin.App.Store.Users.Effects
{
    public class AuthLevelGetListEffect : Effect<AuthLevelGetListAction>
    {
        private readonly IAuthService _authService;

        public AuthLevelGetListEffect(IAuthService authService)
        {
            _authService = authService;
        }

        public override async Task HandleAsync(AuthLevelGetListAction action, IDispatcher dispatcher)
        {
            try
            {
                var response = await _authService.GetAuthLevelsAsync();
                dispatcher.Dispatch(new AuthLevelGetListAction.Success(response.ToList()));
            }
            catch (Exception)
            {
                dispatcher.Dispatch(new AuthLevelGetListAction.Failure("A server error occurred. Unable to get AuthLevles!"));
            }
        }
    }
}
