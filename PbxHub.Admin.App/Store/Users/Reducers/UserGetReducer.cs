using Fluxor;
using PbxHub.Admin.App.Store.Users.Actions;

namespace PbxHub.Admin.App.Store.Users.Reducers
{
    public static class UserGetReducer
    {
        [ReducerMethod]
        public static UsersState OnGetClient(
            UsersState state,
            UserGetAction action
        ) => state with { IsLoading = true, CurUserId = action.UserId };

        [ReducerMethod]
        public static UsersState OnGetClientSuccess(
            UsersState state,
            UserGetAction.Success action
        ) => state with { IsLoading = false, CurUser = action.user };

        [ReducerMethod]
        public static UsersState OnGetClientFailure(
            UsersState state,
            UserGetAction.Failure _
        ) => state with { IsLoading = false };
    }
}
