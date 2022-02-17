using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.CallFlows;
using PbxHub.Common.Shared;

namespace PbxHub.Admin.Components.Shared
{
    public partial class EligibleCallFlowList
    {
        [Parameter] public List<CallFlow> CallFlows { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public bool IsMultiple { get; set; }

        [Parameter] public HashSet<CallFlow> SelectedCallFlows { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public EventCallback<HashSet<CallFlow>> OnSelectedCallFlows { get; set; }

        private MudTable<CallFlow> table;
        private string SearchText = null;

        protected override void OnParametersSet()
        {
            if (SelectedCallFlows == null)
            {
                SelectedCallFlows = new HashSet<CallFlow>();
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
            await OnReloadTable.InvokeAsync(
                new ListParameters
                {
                    PageNumber = state.Page + 1,
                    PageSize = state.PageSize,
                    SearchTerm = SearchText
                }
            );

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
            if (IsMultiple == false)
            {
                if (selectedCallFlows.Count > 0)
                {
                    var callFlow = selectedCallFlows.Last();
                    SelectedCallFlows.Clear();
                    SelectedCallFlows.Add(callFlow);
                }
                else
                {
                    SelectedCallFlows.Clear();
                }
            }
            else
            {
                SelectedCallFlows = selectedCallFlows;
            }

            await OnSelectedCallFlows.InvokeAsync(SelectedCallFlows);
        }
    }
}
