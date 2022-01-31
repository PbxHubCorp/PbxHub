using Fluxor;
using PbxHub.Admin.App.Store.CallerIdPools.Actions;

namespace PbxHub.Admin.App.Store.CallerIdPools.Reducers
{
    public static class CallerIdPoolGetListReducer
    {
        [ReducerMethod]
        public static CallerIdPoolsState OnGetCallerIdPoolList(CallerIdPoolsState state, CallerIdPoolGetListAction action)
            => state with { IsLoading = true, ClientId = action.ClientId };

        [ReducerMethod]
        public static CallerIdPoolsState OnGetCallerIdPoolListSuccess(CallerIdPoolsState state, CallerIdPoolGetListAction.Success action)
            => state with { IsLoading = false, CallerIdPools = action.CallerIdPools };

        [ReducerMethod]
        public static CallerIdPoolsState OnGetCallerIdPoolListFailure(CallerIdPoolsState state, CallerIdPoolGetListAction.Failure _)
            => state with { IsLoading = false };

    }
}
