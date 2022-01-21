using Fluxor;
using Fluxor.Blazor.Web.Components;
using Microsoft.AspNetCore.Components;
using System;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Admin.App.Store.Clients;
using PbxHub.Common.Clients;

namespace PbxHub.Admin.App.Pages.Clients
{
    public class ClientsBase : FluxorComponent
    {
        [Inject] private IDispatcher Dispatcher { get; set; }
        [Inject] protected IState<ClientsState> State { get; set; } = null!;
        [Inject] private IDialogService DialogService { get; set; }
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
            Dispatcher.Dispatch(new ClientsGetListAction(ClientId));
        }


    }
}
