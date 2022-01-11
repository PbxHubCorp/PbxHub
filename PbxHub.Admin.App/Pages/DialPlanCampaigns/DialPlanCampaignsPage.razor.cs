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
        [Inject] public IDispatcher Dispatcher { get; set; }

        [Inject] public IState<DialPlanCampaignState> State { get; set; } = null!;

        [Parameter] public int ClientId { get; set; }

        protected string SearchString = null;
        protected bool? ShowCompleted;
        protected bool? ShowArchived;

        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                State.StateChanged += OnStateChanged;
                InitPage();
            }

            return base.OnAfterRenderAsync(firstRender);
        }

        public void Dispose()
        {
            State.StateChanged -= OnStateChanged;
        }

        private void OnStateChanged(object? sender, DialPlanCampaignState state)
            => InvokeAsync(StateHasChanged);

        private void InitPage()
        {
            Dispatcher.Dispatch(new DialPlanCampaignGetAllAction(ClientId));
        }

        protected bool FilterFunc(DialPlanCampaignVm dialPlanCampaign) =>
            OnFilter(dialPlanCampaign, SearchString, ShowCompleted, ShowArchived);

        private bool OnFilter(DialPlanCampaignVm dialPlanCampaign, string searchString, bool? showCompleted,
            bool? showArchived)
        {
            var name = dialPlanCampaign.CampaignName ?? string.Empty;
            var searchResult = string.IsNullOrEmpty(searchString) || name.Contains(searchString, StringComparison.OrdinalIgnoreCase);
            var completed = !showCompleted.HasValue || dialPlanCampaign.IsComplete == showCompleted;
            var archived = !showArchived.HasValue || dialPlanCampaign.Archived == showArchived;
            return searchResult && completed && archived;
        }

        protected void OnResetFilters()
        {
            SearchString = null;
            ShowCompleted = null;
            ShowArchived = null;
        }


        protected void OnEditHandler(DialPlanCampaignVm context)
        {
            throw new NotImplementedException();
        }

        protected void OnDeleteHandler(DialPlanCampaignVm context)
        {
            throw new NotImplementedException();
        }
    }
}