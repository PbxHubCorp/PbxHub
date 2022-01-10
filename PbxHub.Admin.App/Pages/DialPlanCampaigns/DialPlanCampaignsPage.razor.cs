using Fluxor;
using Fluxor.Blazor.Web.Components;
using Microsoft.AspNetCore.Components;
using PbxHub.Admin.App.Pages.DialPlanCampaigns.Store;
using System;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.DialPlanCampaigns;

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
        
        protected async Task<TableData<DialPlanCampaign>> ServerReload(TableState tableState)
        {
            await Task.CompletedTask;
            Dispatcher.Dispatch(new DialPlanCampaignGetAllAction(ClientId));
            return GetTableData();
        }
        public void Dispose()
        {
            State.StateChanged -= OnStateChanged;
        }
        
        private void OnStateChanged(object? sender, DialPlanCampaignState state)
            => InvokeAsync(StateHasChanged);

        private void InitPage()
        {
        }
        
        private TableData<DialPlanCampaign> GetTableData()
        {
            var currentState = State.Value.DialPlanCampaigns;
            return new TableData<DialPlanCampaign> { TotalItems = currentState.Count, Items = currentState };
        }
    }
}
