using Fluxor;
using Fluxor.Blazor.Web.Components;
using Microsoft.AspNetCore.Components;
using System;
using System.Threading.Tasks;
using PbxHub.Admin.App.Pages.Campaigns.Store;
using PbxHub.Common.Campaigns;

namespace PbxHub.Admin.App.Pages.Campaigns
{
    public class CampaignBase : FluxorComponent, IDisposable
    {
        [Inject] protected IDispatcher Dispatcher { get; set; }

        [Inject] protected IState<CampaignState> State { get; set; } = null!;
        [Inject] protected NavigationManager Nav { get; init; } = null!;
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

        protected void Dispose()
        {
            State.StateChanged -= OnStateChanged;
        }
        
        protected void OnResetFilters()
        {
            SearchString = null;
            ShowCompleted = null;
            ShowArchived = null;
        }

        protected void OnCreate()
        {
            Nav.NavigateTo($"{Nav.BaseUri}client/{ClientId}/campaigns/new");
        }
        
        protected async Task OnEditHandler(CampaignVm context)
        {
        }

        protected async Task OnDeleteHandler(CampaignVm context)
        {
        }
        protected bool FilterFunc(CampaignVm campaign) =>
            OnFilter(campaign, SearchString, ShowCompleted, ShowArchived);

        private bool OnFilter(CampaignVm campaign, string searchString, bool? showCompleted,
            bool? showArchived)
        {
            var name = campaign.CampaignName ?? string.Empty;
            var searchResult = string.IsNullOrEmpty(searchString) || name.Contains(searchString, StringComparison.OrdinalIgnoreCase);
            var completed = !showCompleted.HasValue || campaign.IsComplete == showCompleted;
            var archived = !showArchived.HasValue || campaign.Archived == showArchived;
            return searchResult && completed && archived;
        }
        
        private void OnStateChanged(object? sender, CampaignState state)
            => InvokeAsync(StateHasChanged);

        private void InitPage()
        {
            Dispatcher.Dispatch(new CampaignGetAllAction(ClientId));
        }

        
    }
}