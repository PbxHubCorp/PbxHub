using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.CallFlows;

namespace PbxHub.Admin.Components.Shared
{
    public partial class EligibleCallFlowList
    {
        [Parameter]
        public List<CallFlow> CallFlows { get; set; }

        [Parameter]
        public int TotalItems { get; set; }

        [Parameter]
        public CallFlow SelectedCallFlow { get; set; }

        [Parameter]
        public EventCallback<(int, int, string)> OnReloadTable { get; set; }

        [Parameter]
        public EventCallback<CallFlow> OnSelectedCallFlow { get; set; }

        private HashSet<CallFlow> SelectedCallFlows { get; set; }
        private MudTable<CallFlow> table;
        private string SearchText = null;

        protected override void OnParametersSet()
        {
            if (SelectedCallFlows == null)
            {
                SelectedCallFlows = new HashSet<CallFlow>();
            }

            if (SelectedCallFlow != null)
            {
                SelectedCallFlows.Clear();
                SelectedCallFlows.Add(SelectedCallFlow);
            }

            base.OnParametersSet();
        }

        private void OnSearchHandler(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<CallFlow>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync((state.Page + 1, state.PageSize, SearchText));

            switch (state.SortLabel)
            {
                case "name":
                    CallFlows = (CallFlows.OrderByDirection(state.SortDirection, o => o.name)).ToList();
                    break;
            }

            return new TableData<CallFlow> { TotalItems = TotalItems, Items = CallFlows };
        }

        private async Task OnSelectedItemsChanged(HashSet<CallFlow> selectedCallFlows)
        {
            if (selectedCallFlows.Count > 0)
            {
                SelectedCallFlow = selectedCallFlows.Last();
                SelectedCallFlows.Clear();
                SelectedCallFlows.Add(SelectedCallFlow);
            }
            else
            {
                SelectedCallFlows.Clear();
                SelectedCallFlow = null;
            }

            await OnSelectedCallFlow.InvokeAsync(SelectedCallFlow);
        }
    }
}
