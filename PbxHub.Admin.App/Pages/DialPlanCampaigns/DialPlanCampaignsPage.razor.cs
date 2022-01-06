using Fluxor;
using Fluxor.Blazor.Web.Components;
using Microsoft.AspNetCore.Components;
using PbxHub.Admin.App.Pages.DialPlanCampaigns.Store;
using System;
using System.Threading.Tasks;

namespace PbxHub.Admin.App.Pages.DialPlanCampaigns
{
    public class DialPlanCampaignBase : FluxorComponent, IDisposable
    {
        [Inject]
        public IDispatcher Dispatcher { get; set; }

        [Inject]
        public IState<DialPlanCampaignState> State { get; set; } = null!;

        [Parameter]
        public int ClientId { get; set; }

        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                State.StateChanged += OnStateChanged;
                InitPage();
            }
            return base.OnAfterRenderAsync(firstRender);
        }
        private void OnStateChanged(object? sender, DialPlanCampaignState state)
            => InvokeAsync(StateHasChanged);

        private void InitPage()
        {
            Dispatcher.Dispatch(new DialPlanCampaignGetAllAction(ClientId));
        }

        public void Dispose()
        {
            State.StateChanged -= OnStateChanged;
        }
    }
}
