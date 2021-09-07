using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.CallerIdPools
{
    public partial class CallerIdPoolList
    {
        [Parameter]
        public int ClientId { get; set; }

        [Parameter]
        public List<CallerIdPool> CallerIdPools { get; set; }

        [Parameter]
        public int TotalItems { get; set; }

        [Parameter]
        public EventCallback<int> OnDeleteCallerIdPool { get; set; }

        [Parameter]
        public EventCallback<(int, int, string)> OnReloadTable { get; set; }

        private CallerIdPool SelectedPool { get; set; }
        private MudMessageBox MBox;
        private MudTable<CallerIdPool> table;
        private string SearchText = null;
        private int _clientId;

        protected override void OnInitialized()
        {
            _clientId = ClientId;
            base.OnInitialized();
        }

        protected override void OnParametersSet()
        {
            if (_clientId != ClientId)
            {
                _clientId = ClientId;
                _ = table.ReloadServerData();
            }
            base.OnParametersSet();
        }

        private async Task OnDeleteHandler(CallerIdPool pool)
        {
            SelectedPool = pool;
            bool? result = await MBox.Show();
            if (result != null)
            {
                await OnDeleteCallerIdPool.InvokeAsync(pool.poolId);
                _ = table.ReloadServerData();
            }
        }

        private void OnSearch(string text)
        {
            SearchText = text;
            _ = table.ReloadServerData();
        }

        private async Task<TableData<CallerIdPool>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync((state.Page + 1, state.PageSize, SearchText));

            switch (state.SortLabel)
            {
                case "type_name":
                    CallerIdPools = (CallerIdPools.OrderByDirection(state.SortDirection, o => o.poolTypeName)).ToList();
                    break;
                case "pool_name":
                    CallerIdPools = (CallerIdPools.OrderByDirection(state.SortDirection, o => o.poolName)).ToList();
                    break;
            }

            return new TableData<CallerIdPool> { TotalItems = TotalItems, Items = CallerIdPools };
        }
    }
}