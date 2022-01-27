using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fluxor;
using PbxHub.Admin.App.Store.Users.Actions;


namespace PbxHub.Admin.App.Store.Users.Reducers
{
    public static class UserGetListReducer
    {
        [ReducerMethod]
        public static UsersState OnGetUserList(UsersState state, UserGetListAction action)
            => state with { IsLoading = true, ClientId = action.ClientId };

        [ReducerMethod]
        public static UsersState OnGetUserListSuccess(UsersState state, UserGetListAction.Success action)
            => state with { IsLoading = false, Users = action.Users };

        [ReducerMethod]
        public static UsersState OnGetUserListFailure(UsersState state, UserGetListAction.Failure _)
            => state with { IsLoading = false };
    }
}
