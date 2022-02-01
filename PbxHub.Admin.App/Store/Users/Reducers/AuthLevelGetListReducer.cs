using Fluxor;
using PbxHub.Admin.App.Store.Users.Actions;

namespace PbxHub.Admin.App.Store.Users.Reducers
{
    public static class AuthLevelGetListReducer
    {
        [ReducerMethod]
        public static AuthLevelsState OnGetAuthLevelList(AuthLevelsState state, AuthLevelGetListAction _)
            => state with { IsLoading = true };

        [ReducerMethod]
        public static AuthLevelsState OnGetAuthLevelListSuccess(AuthLevelsState state, AuthLevelGetListAction.Success action)
            => state with { IsLoading = false, AuthLevles = action.AuthLevels };

        [ReducerMethod]
        public static AuthLevelsState OnGetAuthLevelListFailure(AuthLevelsState state, AuthLevelGetListAction.Failure _)
            => state with { IsLoading = false };
    }
}
