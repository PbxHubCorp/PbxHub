using System.Linq;
using Fluxor;
using PbxHub.Admin.App.Store.Users.Actions;

namespace PbxHub.Admin.App.Store.Users.Reducers
{
    public static class UserDeleteReducer
    {
        [ReducerMethod]
        public static UsersState OnDeleteUser(UsersState state, UserDeleteAction _)
            => state with { IsLoading = true };

        [ReducerMethod]
        public static UsersState OnDeleteUserSuccess(UsersState state, UserDeleteAction.Success action)
        {
            if (state.Users is null)
            {
                return new UsersState(null, null);
            }

            var updatedList = state.Users
                .Where(x => x.userId != action.userId)
                .ToList();

            return new UsersState(updatedList, null);
        }

        [ReducerMethod]
        public static UsersState OnDeleteUserFailure(UsersState state, UserDeleteAction _)
            => state with { IsLoading = false };
    }
}
