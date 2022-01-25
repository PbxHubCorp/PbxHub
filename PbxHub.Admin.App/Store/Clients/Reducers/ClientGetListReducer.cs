using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PbxHub.Admin.App.Store.Clients.Actions;
using Fluxor;

namespace PbxHub.Admin.App.Store.Clients.Reducers
{
    public static class ClientGetListReducer
    {
        [ReducerMethod]
        public static ClientsState OnGetClientList(
            ClientsState state,
            ClientGetListAction action
        ) => state with { IsLoading = true, ClientId = action.ClientId };

        [ReducerMethod]
        public static ClientsState OnGetClientListSuccess(
            ClientsState state,
            ClientGetListAction.Success action
        ) => state with { IsLoading = false, Clients = action.Clients };

        [ReducerMethod]
        public static ClientsState OnGetClientListFailure(
            ClientsState state,
            ClientGetListAction.Failure _
        ) => state with { IsLoading = false };
    }
}
