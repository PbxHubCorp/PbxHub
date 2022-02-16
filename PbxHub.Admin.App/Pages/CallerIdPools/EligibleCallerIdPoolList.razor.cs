using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Admin.App.Services;
using PbxHub.Common.CallerIdPools;

namespace PbxHub.Admin.App.Pages.CallerIdPools
{
    public partial class EligibleCallerIdPoolList : ComponentBase
    {
        [Parameter] public int ClientId { get; set; }

        [Parameter] public List<int> SelectedPoolIds { get; set; }
        [Parameter] public bool IsMultiple { get; set; }
        [Parameter] public EventCallback<HashSet<CallerIdPool>> OnSelectedCallerIdPools { get; set; }
        
        [Inject] public IClientsService ClientsService { get; set; } = null!;

        private bool _isLoading = true;
        private MudTable<CallerIdPool> table;
        private string SearchText = null;
        private HashSet<CallerIdPool> SelectedCallerIdPools { get; set; } = new();

        protected override void OnParametersSet()
        {
            SelectedCallerIdPools ??= new HashSet<CallerIdPool>();
            base.OnParametersSet();
        }

        private void OnSearchHandler(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }
        
        private async Task<TableData<CallerIdPool>> Reload(TableState state)
        {
            var callerIdPools = new List<CallerIdPool>();
            var totalItems = 0;
            
            try
            {
                var response = await ClientsService.GetCallerIdPools(ClientId, state.Page + 1, state.PageSize, SearchText);
                callerIdPools = response.Item1.ToList();
                totalItems = response.Item2;
                
                callerIdPools = state.SortLabel switch
                {
                    "pool_name" => (callerIdPools.OrderByDirection(state.SortDirection, o => o.poolName)).ToList(),
                    "pool_type" => (callerIdPools.OrderByDirection(state.SortDirection, o => o.poolTypeName)).ToList(),
                    _ => callerIdPools.ToList()
                };

                foreach (var id in SelectedPoolIds)
                {
                    var callerId = callerIdPools.Find(x => x.poolId == id);
                    SelectedCallerIdPools.Add(callerId);
                }
            }
            catch (Exception _)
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
                    SelectedCallerIdPools.Clear();
                    SelectedCallerIdPools.Add(callerIdPool);
                }
                else
                {
                    SelectedCallerIdPools.Clear();
                }
            }
            else
            {
                SelectedCallerIdPools = selectedCallerIdPools;
            }
            

            await OnSelectedCallerIdPools.InvokeAsync(SelectedCallerIdPools);
        }
    }
}