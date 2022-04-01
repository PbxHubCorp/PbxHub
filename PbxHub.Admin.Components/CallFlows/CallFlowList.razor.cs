using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.CallFlows;
using PbxHub.Common.ToolTip;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.Components.CallFlows
{
    public partial class CallFlowList
    {
        [Parameter] public int ClientId { get; set; }

        [Parameter] public List<CallFlow> CallFlows { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public EventCallback<CallFlow> OnEditCallFlow { get; set; }

        [Parameter] public EventCallback<CallFlow> OnDeleteCallFlow { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public List<ToolTip> ToolTips { get; set; }

        private MudTable<CallFlow> table;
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

        private async Task OnEditHandler(CallFlow callFlow)
        {
            await OnEditCallFlow.InvokeAsync(callFlow);
        }

        private async Task OnDeleteHandler(CallFlow callFlow)
        {
            await OnDeleteCallFlow.InvokeAsync(callFlow);
            _ = table.ReloadServerData();
        }

        private void OnSearch(string text)
        {
            SearchText = text;
            _ = table.ReloadServerData();
        }

        private async Task<TableData<CallFlow>> Reload(TableState state)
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
                case "name":
                    CallFlows = (CallFlows.OrderByDirection(state.SortDirection, o => o.name)).ToList();
                    break;
                case "time_zone_name":
                    CallFlows = (CallFlows.OrderByDirection(state.SortDirection, o => o.timeZoneName)).ToList();
                    break;
            }

            return new TableData<CallFlow> { TotalItems = TotalItems, Items = CallFlows };
        }
    }
}