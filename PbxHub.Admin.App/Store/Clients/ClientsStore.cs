using System.Collections.Generic;
using Fluxor;
using PbxHub.Common.Clients;

namespace PbxHub.Admin.App.Store.Clients
{
    public record ClientsState(        
        List<Client> Clients,
        int ClientId = 0,
        bool IsLoading = false
    );

    public class ClientsFeature : Feature<ClientsState>
    {
        public override string GetName() => "Clients";

        protected override ClientsState GetInitialState() => new(default, new());
    }

    #region Actions

    public record ClientsGetListAction(int ClientId)
    {
        public record Success(List<Client> Clients);
        public record Failure(string ErrorMessage);
    }

    public record ClientAddEditAction(AddEditClientCommand Model)
    {
        public record Success();
        public record Failure(string ErrorMessage);
    }

    #endregion

    #region Reducers

    public static class ClientsReducers
    {
        #region GetList

        [ReducerMethod]
        public static ClientsState OnGetClients(
            ClientsState state,
            ClientsGetListAction action
        ) => state with { IsLoading = true, ClientId = action.ClientId };

        [ReducerMethod]
        public static ClientsState OnGetClientsSuccess(
            ClientsState state,
            ClientsGetListAction.Success action
        ) => state with { IsLoading = false, Clients = action.Clients };

        [ReducerMethod]
        public static ClientsState OnGetClientsFailure(
            ClientsState state,
            ClientsGetListAction.Failure action
        ) => state with { IsLoading = false };

        #endregion

        #region CreateClient

        [ReducerMethod]
        public static ClientsState OnAddEditClient(
            ClientsState state,
            ClientAddEditAction _
        ) => state with { IsLoading = true };

        public static ClientsState OnAddEditClientSuccess(
            ClientsState state,
            ClientAddEditAction.Success _
        ) => state with { IsLoading = false };

        public static ClientsState OnAddEditClientFailure(
            ClientsState state,
            ClientAddEditAction.Failure _
        ) => state with { IsLoading = false };

        #endregion
    }

    #endregion
}
