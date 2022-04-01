using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Admin.App.Services;
using PbxHub.Common.AutoAttendant;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.App.Components.Shared
{
    public partial class EligibleAutoAttendantList
    {
        [Parameter] public int ClientId { get; set; }

        [Parameter] public bool IsMultiple { get; set; }

        [Parameter] public List<int> SelectedIds { get; set; }

        [Parameter] public EventCallback<HashSet<AutoAttendant>> OnSelectedAutoAttendants { get; set; }

        [Inject] private IClientsService ClientsService { get; set; }

        private bool _isLoading = true;
        private MudTable<AutoAttendant> _table;
        private string _searchText = null;
        private HashSet<AutoAttendant> _selectedAttendants = new();

        private void OnSearchHandler(string text)
        {
            _searchText = text;
            _table.ReloadServerData();
        }

        private async Task<TableData<AutoAttendant>> Reload(TableState state)
        {
            _isLoading = true;
            var autoAttendants = new List<AutoAttendant>();
            var totalItems = 0;

            ListParameters param = new ListParameters
            {
                PageNumber = state.Page + 1,
                PageSize = state.PageSize,
                SearchText = _searchText
            };

            try
            {
                var response = await ClientsService.GetAutoAttendantsAsync(ClientId, param);
                autoAttendants = response.Data;
                totalItems = response.TotalRecords;

                autoAttendants = state.SortLabel switch
                {
                    "plan_name" => (autoAttendants.OrderByDirection(state.SortDirection, o => o.planName)).ToList(),
                    _ => autoAttendants
                };

                foreach(var id in SelectedIds)
                {
                    _selectedAttendants.Add(autoAttendants.Find(x => x.id == id));
                }
            }
            catch (Exception)
            {
            }

            _isLoading = false;
            return new TableData<AutoAttendant> { TotalItems = totalItems, Items = autoAttendants };
        }

        private async Task OnSelectedItemsChanged(HashSet<AutoAttendant> selectedAutoAttendants)
        {
            if (IsMultiple == false)
            {
                if (selectedAutoAttendants.Count > 0)
                {
                    var autoAttendant = selectedAutoAttendants.Last();
                    _selectedAttendants.Clear();
                    _selectedAttendants.Add(autoAttendant);
                }
                else
                {
                    _selectedAttendants.Clear();
                }
            }
            else
            {
                _selectedAttendants = selectedAutoAttendants;
            }

            await OnSelectedAutoAttendants.InvokeAsync(_selectedAttendants);
        }
    }
}
