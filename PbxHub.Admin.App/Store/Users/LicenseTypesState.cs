using System.Collections.Generic;
using PbxHub.Common.Users;

namespace PbxHub.Admin.App.Store.Users
{
    public record LicenseTypesState(
        List<LicenseType> LicenseTypes,
        bool IsLoading = false
    );
}
