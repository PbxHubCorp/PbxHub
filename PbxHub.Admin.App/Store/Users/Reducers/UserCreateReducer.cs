using System.Collections.Generic;
using System.Linq;
using Fluxor;
using PbxHub.Admin.App.Store.Users.Actions;
using PbxHub.Common.Users;

namespace PbxHub.Admin.App.Store.Users.Reducers
{
    public static class UserCreateReducer
    {
        [ReducerMethod]
        public static UsersState OnCreateUser(UsersState state, UserCreateAction _)
            => state with { IsLoading = true };

        [ReducerMethod]
        public static UsersState OnCreateUserSuccess(UsersState state, UserCreateAction.Success action)
        {
            var users = state.Users is null ? new List<User>() : state.Users.ToList();

            users.Add(action.user);

            users = users
                .OrderBy(u => u.userId)
                .ToList();

            return new UsersState(users, action.user, state.ClientId, action.user.userId);
        }

        [ReducerMethod]
        public static UsersState OnCreateUserFailure(UsersState state, UserCreateAction _)
            => state with { IsLoading = false };
    }
}
