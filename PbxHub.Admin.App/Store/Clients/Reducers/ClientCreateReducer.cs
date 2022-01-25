using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fluxor;
using PbxHub.Admin.App.Store.Clients.Actions;
using PbxHub.Common.Clients;

namespace PbxHub.Admin.App.Store.Clients.Reducers
{
    public static class ClientCreateReducer
    {
        [ReducerMethod]
        public static ClientsState OnCreateClient(ClientsState state, ClientCreateAction _)
            => state with { IsLoading = true };

        [ReducerMethod]
        public static ClientsState OnCreateClientSuccess(ClientsState state, ClientCreateAction.Success action)
        {
            var clients = state.Clients is null ? new List<Client>() : state.Clients.ToList();

            clients.Add(action.client);

            clients = clients
                .OrderBy(c => c.ClientId)
                .ToList();

            return new ClientsState(clients, action.client, state.ClientId, false);
        }

        [ReducerMethod]
        public static ClientsState OnCreateClientFailure(ClientsState state, ClientCreateAction.Failure _)
            => state with { IsLoading = false };
    }
}
