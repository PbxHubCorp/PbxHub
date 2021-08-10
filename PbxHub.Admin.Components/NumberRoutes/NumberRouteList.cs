using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.NumberRoutes
{
    public partial class NumberRouteList
    {
        [Parameter]
        public int ClientId { get; set; }

        [Parameter]
        public List<NumberRoute> NumberRoutes { get; set; }

        [Parameter]
        public string SearchText { get; set; }

        [Parameter]
        public int TotalItems { get; set; }

        [Parameter]
        public EventCallback<int> OnDeleteNumberRoute { get; set; }

        [Parameter]
        public EventCallback<(int, int)> OnReloadTable { get; set; }

        private List<NumberRoute> FilteredNumberRoutes { get; set; }
        private MudMessageBox MBox { get; set; }
        private NumberRoute SelectedNumberRoute { get; set; }

        protected override void OnParametersSet()
        {
            if (SearchText != null && SearchText.Length > 0)
            {
                FilteredNumberRoutes = NumberRoutes.Where(numberRoute => numberRoute.phoneNumber.ToString().ToLower().Contains(SearchText.ToLower())).ToList();
            }
            else
            {
                FilteredNumberRoutes = NumberRoutes;
            }
            base.OnParametersSet();
        }

        private async Task DeleteNumberRoute(int numberRouteId)
        {
            SelectedNumberRoute = NumberRoutes.Find(x => x.numberRouteId == numberRouteId);
            bool? result = await MBox.Show();
            if (result != null)
            {
                await OnDeleteNumberRoute.InvokeAsync(numberRouteId);
            }
        }

        private async Task<TableData<NumberRoute>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync((state.Page, state.PageSize));

            switch (state.SortLabel)
            {
                case "phone_number":
                    NumberRoutes = (NumberRoutes.OrderByDirection(state.SortDirection, o => o.phoneNumber.ToString("+# (###) ###-####"))).ToList();
                    break;
                case "caller_id":
                    NumberRoutes = (NumberRoutes.OrderByDirection(state.SortDirection, o => o.callerId)).ToList();
                    break;
                case "user_first_name":
                    NumberRoutes = (NumberRoutes.OrderByDirection(state.SortDirection, o => o.userFirstName)).ToList();
                    break;
                case "destination_type_name":
                    NumberRoutes = (NumberRoutes.OrderByDirection(state.SortDirection, o => o.destinationTypeName)).ToList();
                    break;
                case "destination_name":
                    NumberRoutes = (NumberRoutes.OrderByDirection(state.SortDirection, o => o.destinationName)).ToList();
                    break;
                case "pool_name":
                    NumberRoutes = (NumberRoutes.OrderByDirection(state.SortDirection, o => o.callerIdPoolName)).ToList();
                    break;
            }

            return new TableData<NumberRoute> { TotalItems = TotalItems, Items = NumberRoutes };
        }
    }
}