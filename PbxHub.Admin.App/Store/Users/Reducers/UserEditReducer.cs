using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fluxor;
using PbxHub.Admin.App.Store.Users.Actions;
using PbxHub.Common.Users;

namespace PbxHub.Admin.App.Store.Users.Reducers
{
    public static class UserEditReducer
    {
        [ReducerMethod]
        public static UsersState OnEditUser(UsersState state, UserEditAction _)
            => state with { IsLoading = true };

        [ReducerMethod]
        public static UsersState OnEditUserSuccess(UsersState state, UserEditAction.Success action)
        {
            if (state.Users is null)
            {
                return new UsersState(new List<User> { action.user }, action.user);
            }

            var updatedList = state.Users
                .Where(u => u.userId != action.user.userId)
                .ToList();

            return new UsersState(updatedList, action.user, state.ClientId, action.user.userId);
        }

        [ReducerMethod]
        public static UsersState OnEditUserFailure(UsersState state, UserEditAction.Failure _)
            => state with { IsLoading = false };
    }
}
