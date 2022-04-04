using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Admin.App.Services;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.App.Components.Shared
{
    public partial class PbxTimeZoneList
    {
        [Parameter] public PbxTimeZone SelectedPbxTimeZone { get; set; }

        [Parameter] public EventCallback<PbxTimeZone> OnSelectedPbxTimeZone { get; set; }

        [Inject] private IClientsService ClientsService { get; set; }

        private bool _isLoading = true;
        private MudTable<PbxTimeZone> _table;
        private string _searchText = null;
        private HashSet<PbxTimeZone> _selectedTimeZones = new();

        private void OnSearchHandler(string text)
        {
            _searchText = text;
            _table.ReloadServerData();
        }

        private async Task<TableData<PbxTimeZone>> Reload(TableState state)
        {
            _isLoading = true;
            var timezones = new List<PbxTimeZone>();
            var totalItems = 0;

            ListParameters param = new ListParameters
            {
                PageNumber = state.Page + 1,
                PageSize = state.PageSize,
                SearchText = _searchText
            };

            try
            {
                var response = await ClientsService.GetTimeZonesAsync(param);
                timezones = response.Data;
                totalItems = response.TotalRecords;

                timezones = state.SortLabel switch
                {
                    "standard_name" => (timezones.OrderByDirection(state.SortDirection, o => o.standardName)).ToList(),
                    _ => timezones
                };

                _selectedTimeZones.Add(timezones.Find(x => x.timeZoneId == SelectedPbxTimeZone.timeZoneId));
            }
            catch (Exception)
            {
            }

            _isLoading = false;
            return new TableData<PbxTimeZone> { TotalItems = totalItems, Items = timezones };
        }

        private async Task OnSelectedItemsChanged(HashSet<PbxTimeZone> selectedPbxTimeZones)
        {
            if (selectedPbxTimeZones.Count > 0)
            {
                SelectedPbxTimeZone = selectedPbxTimeZones.Last();
                _selectedTimeZones.Clear();
                _selectedTimeZones.Add(SelectedPbxTimeZone);
            }
            else
            {
                _selectedTimeZones.Clear();
                SelectedPbxTimeZone = null;
            }

            await OnSelectedPbxTimeZone.InvokeAsync(SelectedPbxTimeZone);
        }
    }
}
