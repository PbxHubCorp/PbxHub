using System.Collections.Generic;
using PbxHub.Common.Users;

namespace PbxHub.Admin.App.Store.Users.Actions
{
    public record LicenseTypeGetListAction()
    {
        public record Success(List<LicenseType> LicenseTypes);
        public record Failure(string ErrorMessage);
    }
}
