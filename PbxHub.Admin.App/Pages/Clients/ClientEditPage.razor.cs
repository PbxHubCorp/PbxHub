using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using Fluxor;
using Fluxor.Blazor.Web.Components;
using PbxHub.Admin.App.Store.Clients;
using PbxHub.Admin.App.Store.Clients.Actions;
using PbxHub.Common.Clients;

namespace PbxHub.Admin.App.Pages.Clients
{
    public class ClientEditPageBase : FluxorComponent
    {
        [Inject] private IDispatcher Dispatcher { get; set; }
        [Inject] protected IState<ClientsState> State { get; set; } = null!;
        [Inject] private NavigationManager Nav { get; set; }

        [Parameter] public int ClientId { get; set; }

        private bool IsEditPage { get => ClientId > 0; }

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

        private void OnStateChanged(object? sender, ClientsState state)
            => InvokeAsync(StateHasChanged);

        private void InitPage()
        {
            if (IsEditPage)
            {
                Dispatcher.Dispatch(new ClientGetAction(ClientId));
            }
            else
            {
                Dispatcher.Dispatch(new ClientGetAction(0));
            }

            return;
        }

        public void GotoList()
        {
            Nav.NavigateTo($"{Nav.BaseUri}clients");
        }

        public void SaveClient(Client client)
        {
            if (IsEditPage)
            {
                Dispatcher.Dispatch(new ClientEditAction(ClientId, client));
            }
            else
            {
                Dispatcher.Dispatch(new ClientCreateAction(client));
            }    
        }

        public void DiscardClient()
        {
            InitPage();
        }
    }
}
