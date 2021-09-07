using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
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
        public int TotalItems { get; set; }

        [Parameter]
        public EventCallback<int> OnDeleteNumberRoute { get; set; }

        [Parameter]
        public EventCallback<(int, int, string)> OnReloadTable { get; set; }

        private NumberRoute SelectedNumberRoute { get; set; }
        private MudMessageBox MBox;
        private MudTable<NumberRoute> table;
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

        private async Task OnDeleteHandler(NumberRoute numberRoute)
        {
            SelectedNumberRoute = numberRoute;
            bool? result = await MBox.Show();
            if (result != null)
            {
                await OnDeleteNumberRoute.InvokeAsync(numberRoute.numberRouteId);
                _ = table.ReloadServerData();
            }
        }

        private void OnSearch(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<NumberRoute>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync((state.Page + 1, state.PageSize, SearchText));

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