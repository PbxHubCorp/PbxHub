using System.Collections.Generic;
using PbxHub.Common.Auth;

namespace PbxHub.Admin.App.Store.Users
{
    public record AuthLevelsState(
        List<AuthLevel> AuthLevles,
        bool IsLoading = false
    );
}
