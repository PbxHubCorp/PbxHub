using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Reporting;
using PbxHub.Common.ToolTip;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.Components.Reporting
{
    public partial class FilterList
    {
        [Parameter] public int ClientId { get; set; }

        [Parameter] public List<Filter> Filters { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public EventCallback<Filter> OnEditFilter { get; set; }

        [Parameter] public EventCallback<Filter> OnDeleteFilter { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public List<ToolTip> ToolTips { get; set; }

        private MudTable<Filter> table;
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

        private void OnSearchHandler(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task OnEditHandler(Filter filter)
        {
            await OnEditFilter.InvokeAsync(filter);
        }

        private async Task OnDeleteHandler(Filter filter)
        {
            await OnDeleteFilter.InvokeAsync(filter);
            _ = table.ReloadServerData();
        }

        private async Task<TableData<Filter>> Reload(TableState state)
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
                case "report_name":
                    Filters = (Filters.OrderByDirection(state.SortDirection, o => o.filterName)).ToList();
                    break;
                case "type":
                    Filters = (Filters.OrderByDirection(state.SortDirection, o => o.typeStr)).ToList();
                    break;
            }

            return new TableData<Filter> { TotalItems = TotalItems, Items = Filters };
        }
    }
}
