using Microsoft.AspNetCore.Components;
using System;
using System.Threading.Tasks;
using Fluxor;
using Fluxor.Blazor.Web.Components;
using MudBlazor;
using PbxHub.Admin.App.Dialogs.Clients;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Store.Clients;
using PbxHub.Admin.App.Store.Clients.Actions;
using PbxHub.Common.Auth;

namespace PbxHub.Admin.App.Pages.Clients
{
    public class ClientsPageBase : FluxorComponent
    {
        [Inject] private IDispatcher Dispatcher { get; set; }
        [Inject] protected IState<ClientsState> State { get; set; } = null!;
        [Inject] private NavigationManager Nav { get; set; }
        [Inject] private IDialogService DialogService { get; set; }
        [Inject] private IClientsService ClientsService { get; set; }        
        [Parameter] public int ClientId { get; set; }

        protected string SearchString = null;

        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                State.StateChanged += OnStateChanged;
                InitPage();
            }

            return base.OnAfterRenderAsync(firstRender);
        }

        protected override void Dispose(bool disposing)
        {
            State.StateChanged -= OnStateChanged;
            base.Dispose(disposing);
        }

        protected void OnResetFilters()
        {
            SearchString = null;
        }

        private void OnStateChanged(object? sender, ClientsState state)
            => InvokeAsync(StateHasChanged);

        private void InitPage()
        {
            Dispatcher.Dispatch(new ClientGetListAction(ClientId));
        }

        public void GotoNewURL()
        {
            Nav.NavigateTo($"{Nav.BaseUri}clients/new");
        }

        public void EditClient(int clientId)
        {
            Nav.NavigateTo($"{Nav.BaseUri}clients/{clientId}");
        }

        public async Task DeleteClient(int clientId)
        {
            var dialog = DialogService.Show<ConfirmPasswordDlg>(null);
            var result = await dialog.Result;

            if (result.Cancelled)
            {
                return;
            }

            LoginInfo loginInfo = (LoginInfo)result.Data;
            var (ret, message) = await ClientsService.GetPermission(loginInfo.email, loginInfo.password);

            if (ret == true)
            {
                Dispatcher.Dispatch(new ClientDeleteAction(clientId));
            }
        }
    }
}
