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
    public static class ClientEditReducer
    {
        [ReducerMethod]
        public static ClientsState OnEditClient(ClientsState state, ClientEditAction _)
            => state with { IsLoading = true };

        [ReducerMethod]
        public static ClientsState OnEditClientSuccess(ClientsState state, ClientEditAction.Success action)
        {
            if (state.Clients is null)
            {
                return new ClientsState(new List<Client> { action.client }, action.client);
            }

            var updatedList = state.Clients
                .Where(c => c.ClientId != action.client.ClientId)
                .ToList();

            updatedList.Add(action.client);
            updatedList = updatedList
                .OrderBy(c => c.ClientId)
                .ToList();

            return new ClientsState(updatedList, action.client, state.ClientId, false);
        }

        [ReducerMethod]
        public static ClientsState OnEditClientFailure(ClientsState state, ClientEditAction.Failure _)
            => state with { IsLoading = false };
    }
}
