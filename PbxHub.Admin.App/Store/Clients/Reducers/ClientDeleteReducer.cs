using System.Linq;
using Fluxor;
using PbxHub.Admin.App.Store.Clients.Actions;

namespace PbxHub.Admin.App.Store.Clients.Reducers
{
    public static class ClientDeleteReducer
    {
        [ReducerMethod]
        public static ClientsState OnDeleteClient(ClientsState state, ClientDeleteAction _)
            => state with { IsLoading = true };

        [ReducerMethod]
        public static ClientsState OnDeleteClientSuccess(ClientsState state, ClientDeleteAction.Success action)
        {
            if (state.Clients is null)
            {
                return new ClientsState(null, null);
            }

            var updatedList = state.Clients
                .Where(x => x.ClientId != action.clientId)
                .ToList();


            return new ClientsState(updatedList, null);
        }

        [ReducerMethod]
        public static ClientsState OnDeleteClientFailure(ClientsState state, ClientDeleteAction.Failure _)
            => state with { IsLoading = false };
    }
}
