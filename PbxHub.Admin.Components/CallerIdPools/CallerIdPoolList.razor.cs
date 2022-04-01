using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.CallerIdPools;
using PbxHub.Common.ToolTip;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.Components.CallerIdPools
{
    public partial class CallerIdPoolList
    {
        [Parameter] public int ClientId { get; set; }

        [Parameter] public List<CallerIdPool> CallerIdPools { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public EventCallback<CallerIdPool> OnEditCallerIdPool { get; set; }

        [Parameter] public EventCallback<CallerIdPool> OnDeleteCallerIdPool { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public List<ToolTip> ToolTips { get; set; }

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

        private string GetToolTip(string name)
        {
            if (ToolTips == null)
            {
                return string.Empty;
            }

            var tooltip = ToolTips.Find(x => x.name.ToLower() == name.ToLower());

            if (tooltip == null)
            {
                return string.Empty;
            }
            else
            {
                return tooltip.description;
            }
        }

        private async Task OnEditHandler(CallerIdPool pool)
        {
            await OnEditCallerIdPool.InvokeAsync(pool);
        }

        private async Task OnDeleteHandler(CallerIdPool pool)
        {
            await OnDeleteCallerIdPool.InvokeAsync(pool);
            _ = table.ReloadServerData();
        }

        private void OnSearch(string text)
        {
            SearchText = text;
            _ = table.ReloadServerData();
        }

        private async Task<TableData<CallerIdPool>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync(
                new ListParameters
                {
                    PageNumber = state.Page + 1,
                    PageSize = state.PageSize,
                    SearchText = SearchText
                }
            );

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