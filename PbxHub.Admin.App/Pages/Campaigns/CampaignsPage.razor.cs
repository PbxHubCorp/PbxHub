using Fluxor;
using Fluxor.Blazor.Web.Components;
using Microsoft.AspNetCore.Components;
using System;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Admin.App.MessageBoxes;
using PbxHub.Admin.App.Pages.Campaigns.Store;
using PbxHub.Common.Campaigns;

namespace PbxHub.Admin.App.Pages.Campaigns
{
    public class CampaignBase : FluxorComponent
    {
        [Inject] private IDispatcher Dispatcher { get; set; }

        [Inject] protected IState<CampaignState> State { get; set; } = null!;
        [Inject] private IDialogService DialogService { get; set; }
        [Parameter] public int ClientId { get; set; }
        protected DeleteMessageBox MessageBox { get; set; }
        protected string MessageText { get; set; }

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

        protected override void Dispose(bool disposing)
        {
            State.StateChanged -= OnStateChanged;
            base.Dispose(disposing);
        }

        protected void OnResetFilters()
        {
            SearchString = null;
            ShowCompleted = null;
            ShowArchived = null;
        }

        protected async Task OnAddCampaign()
        {
            var parameters = new DialogParameters { ["ClientId"] = ClientId };
            var dialog = DialogService.Show<AddEditCampaignDialog>(null, parameters);
            var result = await dialog.Result;

            if (result.Data is AddEditCampaignCommand addCampaign)
            {
                Dispatcher.Dispatch(new CampaignAddEditAction(addCampaign));
            }
        }

        protected async Task OnEditCampaign(Campaign context)
        {
            var parameters = new DialogParameters { ["ClientId"] = ClientId };

            var editModel = new AddEditCampaignCommand()
            {
                Id = context.Id,
                Name = context.Name,
                ClientId = context.ClientId,
                CallerId = context.CallerId,
                // CampaignType = context,
                // PostbackUrl = context.P
                // AgentSelectionType
                StartDateTime = context.StartDialDate
            };

            parameters.Add("AddEditModel", editModel);

            var dialog = DialogService.Show<AddEditCampaignDialog>(null, parameters);
            var result = await dialog.Result;

            if (result.Data is AddEditCampaignCommand editCampaign)
            {
                Dispatcher.Dispatch(new CampaignAddEditAction(editCampaign));
            }
        }

        protected async Task OnDeleteCampaign(Campaign context)
        {
            MessageText = $"Are you sure you want to archive this Campaign? \"{context.Name}\"?";
            var result = await MessageBox.Show();
            if (result != null)
            {
                Dispatcher.Dispatch(new CampaignDeleteAction(context));
            }
        }

        protected bool FilterFunc(Campaign campaign) =>
            OnFilter(campaign, SearchString, ShowCompleted, ShowArchived);

        private bool OnFilter(Campaign campaign, string searchString, bool? showCompleted,
            bool? showArchived)
        {
            var name = campaign.Name ?? string.Empty;
            var searchResult = string.IsNullOrEmpty(searchString) ||
                               name.Contains(searchString, StringComparison.OrdinalIgnoreCase);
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