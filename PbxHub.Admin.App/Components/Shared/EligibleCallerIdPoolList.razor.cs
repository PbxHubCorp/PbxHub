using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Admin.App.Services;
using PbxHub.Common.CallerIdPools;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.App.Components.Shared
{
    public partial class EligibleCallerIdPoolList
    {
        [Parameter] public int ClientId { get; set; }
        [Parameter] public List<int> SelectedPoolIds { get; set; }
        [Parameter] public bool IsMultiple { get; set; }
        [Parameter] public EventCallback<HashSet<CallerIdPool>> OnSelectedCallerIdPools { get; set; }
        [Inject] public IClientsService ClientsService { get; set; } = null!;

        private bool _isLoading = true;
        private MudTable<CallerIdPool> _table;
        private string _searchText = null;
        private HashSet<CallerIdPool> _selectedCallerIdPools = new();

        private void OnSearchHandler(string text)
        {
            _searchText = text;
            _table.ReloadServerData();
        }
        
        private async Task<TableData<CallerIdPool>> Reload(TableState state)
        {
            var callerIdPools = new List<CallerIdPool>();
            var totalItems = 0;

            ListParameters param = new ListParameters
            {
                PageNumber = state.Page + 1,
                PageSize = state.PageSize,
                SearchText = _searchText
            };
            
            try
            {
                var response = await ClientsService.GetCallerIdPoolsAsync(ClientId, param);
                callerIdPools = response.Data;
                totalItems = response.TotalRecords;
                
                callerIdPools = state.SortLabel switch
                {
                    "pool_name" => (callerIdPools.OrderByDirection(state.SortDirection, o => o.poolName)).ToList(),
                    "pool_type" => (callerIdPools.OrderByDirection(state.SortDirection, o => o.poolTypeName)).ToList(),
                    _ => callerIdPools.ToList()
                };

                foreach (var id in SelectedPoolIds)
                {
                    var callerId = callerIdPools.Find(x => x.poolId == id);
                    _selectedCallerIdPools.Add(callerId);
                }
            }
            catch (Exception)
            {
                // ignored
            }
            
            _isLoading = false;
            return new TableData<CallerIdPool> { TotalItems = totalItems, Items = callerIdPools };
        }

        private async Task OnSelectedItemsChanged(HashSet<CallerIdPool> selectedCallerIdPools)
        {
            if (IsMultiple == false)
            {
                if (selectedCallerIdPools.Count > 0)
                {
                    var callerIdPool = selectedCallerIdPools.Last();
                    _selectedCallerIdPools.Clear();
                    _selectedCallerIdPools.Add(callerIdPool);
                }
                else
                {
                    _selectedCallerIdPools.Clear();
                }
            }
            else
            {
                _selectedCallerIdPools = selectedCallerIdPools;
            }
            

            await OnSelectedCallerIdPools.InvokeAsync(_selectedCallerIdPools);
        }
    }
}