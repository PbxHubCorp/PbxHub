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
    public class LicenseTypeGetListEffect : Effect<LicenseTypeGetListAction>
    {
        private readonly IUsersService _usersService;

        public LicenseTypeGetListEffect(IUsersService usersService)
        {
            _usersService = usersService;
        }

        public override async Task HandleAsync(LicenseTypeGetListAction action, IDispatcher dispatcher)
        {
            try
            {
                var response = await _usersService.GetLicenseTypesAsync();
                dispatcher.Dispatch(response.Succeeded
                    ? new LicenseTypeGetListAction.Success(response.Data)
                    : new LicenseTypeGetListAction.Failure(response.Error));
            }
            catch (Exception)
            {
                dispatcher.Dispatch(new LicenseTypeGetListAction.Failure("A server error occurred. Unable to get LicenseTypes!"));
            }
        }
    }
}
