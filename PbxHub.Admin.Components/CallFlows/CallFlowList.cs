using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.CallFlows
{
    public partial class CallFlowList
    {
        [Parameter]
        public int ClientId { get; set; }

        [Parameter]
        public List<CallFlow> CallFlows { get; set; }

        [Parameter]
        public string SearchText { get; set; }

        [Parameter]
        public int TotalItems { get; set; }

        [Parameter]
        public EventCallback<int> OnDeleteCallFlow { get; set; }

        [Parameter]
        public EventCallback<(int, int)> OnReloadTable { get; set; }

        private List<CallFlow> FilteredCallFlows { get; set; }
        private MudMessageBox MBox { get; set; }
        private CallFlow SelectedCallFlow { get; set; }

        protected override void OnParametersSet()
        {
            if (SearchText != null && SearchText.Length > 0)
            {
                FilteredCallFlows = CallFlows.Where(callFlow => callFlow.name.ToLower().Contains(SearchText.ToLower())).ToList();
            }
            else
            {
                FilteredCallFlows = CallFlows;
            }
            base.OnParametersSet();
        }

        private async Task DeleteCallFlow(int id)
        {
            SelectedCallFlow = CallFlows.Find(x => x.id == id);
            bool? result = await MBox.Show();
            if (result != null)
            {
                await OnDeleteCallFlow.InvokeAsync(id);
            }
        }

        private async Task<TableData<CallFlow>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync((state.Page, state.PageSize));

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