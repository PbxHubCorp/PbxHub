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
    public partial class CampaignsPage
    {
        [CascadingParameter]
        public MainLayout Layout { get; set; }
        
        [CascadingParameter]
        public Error Error { get; set; }
        [Parameter] public int ClientId { get; set; }

        [Inject] private ICampaignService CampaignService { get; set; } = null!;
        [Inject] private NavigationManager Nav { get; set; }

        private MudTable<Campaign> _table;
        private readonly int[] _pageSizeOptions = { 5, 10, 25, 50, 100 };
        private DeleteMessageBox MessageBox { get; set; }
        private string MessageText { get; set; }
        private bool _isLoading;
        private string _searchString;
        private bool? _showCompleted;
        private bool? _showArchived;
        private bool _showFilters;

        private void OnShowFilters() => _showFilters = !_showFilters;
        private async Task<TableData<Campaign>> ServerReload(TableState state)
        {
            _isLoading = true;
            int totalItems = default;
            var campaigns = new List<Campaign>();
            
            
            var campaignListParameters = new CampaignListParameters
            {
                SearchTerm = _searchString,
                PageNumber = state.Page + 1,
                PageSize = state.PageSize,
                ShowArchived = _showArchived,
                ShowCompleted = _showCompleted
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
            
            _isLoading = false;
            return new TableData<Campaign> { TotalItems = totalItems, Items = campaigns };
        }
        
        private void OnResetFilters()
        {
            _searchString = null;
            _showCompleted = null;
            _showArchived = null;
            _table.ReloadServerData();
        }

        private static string ToYesNo(bool value) => value ? "YES" : "NO";

        private Task OnAddCampaign()
        {
            Nav.NavigateTo($"{Nav.BaseUri}client/{ClientId}/campaigns/new");
            return Task.CompletedTask;
        }
        
        private Task OnEditCampaign(Campaign context)
        {
            Nav.NavigateTo($"{Nav.BaseUri}client/{ClientId}/campaigns/{context.Id}");
            return Task.CompletedTask;
        }

        private async Task OnDeleteCampaign(Campaign context)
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
                    _ = _table.ReloadServerData();
                }
            }
            catch (Exception e)
            {
                await Layout.AddNotification("A server error occurred. Unable to delete campaign!",
                    NotificationType.Error);
                Error.ProcessError(e);
            }
        }

        private void OnSearch(string searchText)
        {
            _searchString = searchText;
            _table.ReloadServerData();
        }
        
        private void HandleShowCompletedCheckedChanged (bool? isChecked)
        {
            _showCompleted = isChecked;
            _table.ReloadServerData();
        }
        
        private void HandleShowArchivedCheckedChanged (bool? isChecked)
        {
            _showArchived = isChecked;
            _table.ReloadServerData();
        }
    }
}