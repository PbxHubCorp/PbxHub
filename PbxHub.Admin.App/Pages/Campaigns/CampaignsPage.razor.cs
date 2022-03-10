using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Admin.App.Helpers;
using PbxHub.Admin.App.MessageBoxes;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Shared;
using PbxHub.Common.Campaigns;

namespace PbxHub.Admin.App.Pages.Campaigns
{
    public class CampaignBase : ComponentBase
    {
        [CascadingParameter]
        public MainLayout Layout { get; set; }
        
        [CascadingParameter]
        public Error Error { get; set; }
        [Parameter] public int ClientId { get; set; }
        
        [Inject] private IDialogService DialogService { get; set; }
        [Inject] private ICampaignService CampaignService { get; set; } = null!;
        [Inject] private NavigationManager Nav { get; set; }

        protected MudTable<Campaign> Table;
        protected readonly int[] PageSizeOptions = { 5, 10, 25, 50, 100 };
        protected DeleteMessageBox MessageBox { get; set; }
        protected string MessageText { get; set; }
        protected bool IsLoading;
        private string _searchString;
        protected bool? ShowCompleted;
        protected bool? ShowArchived;
        protected bool ShowFilters;

        protected void OnShowFilters() => ShowFilters = !ShowFilters;
        protected async Task<TableData<Campaign>> ServerReload(TableState state)
        {
            IsLoading = true;
            int totalItems = default;
            var campaigns = new List<Campaign>();
            
            
            var campaignListParameters = new CampaignListParameters
            {
                SearchTerm = _searchString,
                PageNumber = state.Page + 1,
                PageSize = state.PageSize,
                ShowArchived = ShowArchived,
                ShowCompleted = ShowCompleted
            };
            
            try
            {
                var response = await CampaignService.GetCampaignsAsync(ClientId, campaignListParameters);
                
                if (!response.Succeeded)
                {
                    await Layout.AddNotification(response.Error, NotificationType.Error);
                    return new TableData<Campaign>();
                }
                
                campaigns = response.Data;
                totalItems = response.TotalRecords;

                
            }
            catch (Exception e)
            {
                await Layout.AddNotification("A server error occurred. Unable to get campaigns!", NotificationType.Error);
                Error.ProcessError(e);
            }
            
            IsLoading = false;
            return new TableData<Campaign> { TotalItems = totalItems, Items = campaigns };
        }
        
        protected void OnResetFilters()
        {
            _searchString = null;
            ShowCompleted = null;
            ShowArchived = null;
            Table.ReloadServerData();
        }

        protected static string ToYesNo(bool value) => value ? "YES" : "NO";

        protected Task OnAddCampaign()
        {
            Nav.NavigateTo($"{Nav.BaseUri}client/{ClientId}/campaigns/new");
            return Task.CompletedTask;
        }
        
        protected Task OnEditCampaign(Campaign context)
        {
            Nav.NavigateTo($"{Nav.BaseUri}client/{ClientId}/campaigns/{context.Id}");
            return Task.CompletedTask;
        }

        protected async Task OnDeleteCampaign(Campaign context)
        {
            MessageText = $"Are you sure you want to archive this Campaign? \"{context.Name}\"?";
            var result = await MessageBox.Show();
            if (result == null) return;
            
            try
            {
                var response = await CampaignService.DeleteAsync(context);
                if (!response.Succeeded)
                {
                    await Layout.AddNotification(response.Error, NotificationType.Error);
                }
                else
                {
                    await Layout.AddNotification("Campaign removed successfully!", NotificationType.Success);
                    _ = Table.ReloadServerData();
                }
            }
            catch (Exception e)
            {
                await Layout.AddNotification("A server error occurred. Unable to delete campaign!",
                    NotificationType.Error);
                Error.ProcessError(e);
            }
        }

        protected void OnSearch(string searchText)
        {
            _searchString = searchText;
            Table.ReloadServerData();
        }
        
        protected void HandleShowCompletedCheckedChanged (bool? isChecked)
        {
            ShowCompleted = isChecked;
            Table.ReloadServerData();
        }
        
        protected void HandleShowArchivedCheckedChanged (bool? isChecked)
        {
            ShowArchived = isChecked;
            Table.ReloadServerData();
        }
    }
}