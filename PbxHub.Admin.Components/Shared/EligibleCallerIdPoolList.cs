using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.CallerIdPools;

namespace PbxHub.Admin.Components.Shared
{
    public partial class EligibleCallerIdPoolList
    {
        [Parameter]
        public List<CallerIdPool> CallerIdPools { get; set; }

        [Parameter]
        public int TotalItems { get; set; }

        [Parameter]
        public bool IsMultiple { get; set; }

        [Parameter]
        public HashSet<CallerIdPool> SelectedCallerIdPools { get; set; }

        [Parameter]
        public EventCallback<(int, int, string)> OnReloadTable { get; set; }

        [Parameter]
        public EventCallback<HashSet<CallerIdPool>> OnSelectedCallerIdPools { get; set; }

        private MudTable<CallerIdPool> table;
        private string SearchText = null;

        protected override void OnParametersSet()
        {
            if (SelectedCallerIdPools == null)
            {
                SelectedCallerIdPools = new HashSet<CallerIdPool>();
            }

            base.OnParametersSet();
        }

        private void OnSearchHandler(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<CallerIdPool>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync((state.Page + 1, state.PageSize, SearchText));

            switch (state.SortLabel)
            {
                case "pool_name":
                    CallerIdPools = (CallerIdPools.OrderByDirection(state.SortDirection, o => o.poolName)).ToList();
                    break;
                case "pool_type":
                    CallerIdPools = (CallerIdPools.OrderByDirection(state.SortDirection, o => o.poolTypeName)).ToList();
                    break;
            }

            return new TableData<CallerIdPool> { TotalItems = TotalItems, Items = CallerIdPools };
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
