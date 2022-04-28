using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.AutoAttendant;
using PbxHub.Common.ToolTip;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.Components.AutoAttendants
{
    public partial class DigitRouteList
    {
        [Parameter] public List<DigitRoute> DigitRoutes { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public EventCallback<DigitRoute> OnEditRouting { get; set; }

        [Parameter] public List<ToolTip> ToolTips { get; set; }

        private MudTable<DigitRoute> table;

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

        private async Task<TableData<DigitRoute>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync(new ListParameters());
            return new TableData<DigitRoute> { TotalItems = TotalItems, Items = DigitRoutes };
        }

        private async Task OnEditRoutingHandler(DigitRoute routing)
        {
            await OnEditRouting.InvokeAsync(routing);
        }
    }
}
