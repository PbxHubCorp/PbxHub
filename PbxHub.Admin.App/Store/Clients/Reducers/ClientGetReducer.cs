using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fluxor;
using PbxHub.Admin.App.Store.Clients.Actions;

namespace PbxHub.Admin.App.Store.Clients.Reducers
{
    public static class ClientGetReducer
    {
        [ReducerMethod]
        public static ClientsState OnGetClient(
            ClientsState state,
            ClientGetAction action
        ) => state with { IsLoading = true, ClientId = action.ClientId };

        [ReducerMethod]
        public static ClientsState OnGetClientSuccess(
            ClientsState state,
            ClientGetAction.Success action
        ) => state with { IsLoading = false, CurClient = action.Client };

        [ReducerMethod]
        public static ClientsState OnGetClientFailure(
            ClientsState state,
            ClientGetAction.Failure _
        ) => state with { IsLoading = false };
    }
}
