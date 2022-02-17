using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.NumberRoutes;
using PbxHub.Common.ToolTip;
using PbxHub.Common.Shared;

namespace PbxHub.Admin.Components.NumberRoutes
{
    public partial class NumberRouteList
    {
        [Parameter] public int ClientId { get; set; }

        [Parameter] public List<NumberRoute> NumberRoutes { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public EventCallback<NumberRoute> OnEditNumberRoute { get; set; }

        [Parameter] public EventCallback<NumberRoute> OnDeleteNumberRoute { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public List<ToolTip> ToolTips { get; set; }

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

        private async Task OnEditHandler(NumberRoute numberRoute)
        {
            await OnEditNumberRoute.InvokeAsync(numberRoute);
        }

        private async Task OnDeleteHandler(NumberRoute numberRoute)
        {
            await OnDeleteNumberRoute.InvokeAsync(numberRoute);
            _ = table.ReloadServerData();
        }

        private void OnSearch(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<NumberRoute>> Reload(TableState state)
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