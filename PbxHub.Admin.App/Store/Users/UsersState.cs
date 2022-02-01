using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PbxHub.Common.Users;

namespace PbxHub.Admin.App.Store.Users
{
    public record UsersState(
        List<User> Users,
        User CurUser,
        int ClientId = 0,
        int CurUserId = 0,
        bool IsLoading = false
    );
}
