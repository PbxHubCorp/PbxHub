using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.AutoAttendant;

namespace PbxHub.Admin.Components.AutoAttendants
{
    public partial class DigitRouteList
    {
        [Parameter]
        public List<DigitRoute> DigitRoutes { get; set; }

        [Parameter]
        public int TotalItems { get; set; }

        [Parameter]
        public EventCallback<(int, int)> OnReloadTable { get; set; }

        [Parameter]
        public EventCallback<DigitRoute> OnEditRouting { get; set; }

        private MudTable<DigitRoute> table;

        private async Task<TableData<DigitRoute>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync((state.Page + 1, state.PageSize));

            switch (state.SortLabel)
            {
                case "digit_name":
                    DigitRoutes = (DigitRoutes.OrderByDirection(state.SortDirection, o => o.digit)).ToList();
                    break;
                case "destination_type":
                    DigitRoutes = (DigitRoutes.OrderByDirection(state.SortDirection, o => o.destinationType)).ToList();
                    break;
                case "destination_name":
                    DigitRoutes = (DigitRoutes.OrderByDirection(state.SortDirection, o => o.destinationName)).ToList();
                    break;
            }

            return new TableData<DigitRoute> { TotalItems = TotalItems, Items = DigitRoutes };
        }

        private async Task OnEditRoutingHandler(DigitRoute routing)
        {
            await OnEditRouting.InvokeAsync(routing);
        }
    }
}
