using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.NumberRoutes;
using PbxHub.Common.ToolTip;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.Components.Maintenance
{
    public partial class RootPhoneNumberList
    {
        [Parameter] public List<RootPhoneNumber> RootPhoneNumbers { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public EventCallback<RootPhoneNumber> OnDeleteRootPhoneNumber { get; set; }

        [Parameter] public EventCallback<RootPhoneNumber> OnEditRootPhoneNumber { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public List<ToolTip> ToolTips { get; set; }

        private MudTable<RootPhoneNumber> table;
        private string SearchText = null;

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

        private async Task OnEditHandler(RootPhoneNumber rootPhoneNumber)
        {
            await OnEditRootPhoneNumber.InvokeAsync(rootPhoneNumber);
            _ = table.ReloadServerData();
        }

        private async Task OnDeleteHandler(RootPhoneNumber rootPhoneNumber)
        {
            await OnDeleteRootPhoneNumber.InvokeAsync(rootPhoneNumber);
            _ = table.ReloadServerData();
        }

        private void OnSearch(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<RootPhoneNumber>> Reload(TableState state)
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
                case "client_name":
                    RootPhoneNumbers = (RootPhoneNumbers.OrderByDirection(state.SortDirection, o => o.clientName)).ToList();
                    break;
                case "phone_number":
                    RootPhoneNumbers = (RootPhoneNumbers.OrderByDirection(state.SortDirection, o => o.phoneNumber.phoneNumber1)).ToList();
                    break;
                case "has_route":
                    RootPhoneNumbers = (RootPhoneNumbers.OrderByDirection(state.SortDirection, o => o.hasRoute)).ToList();
                    break;
            }

            return new TableData<RootPhoneNumber> { TotalItems = TotalItems, Items = RootPhoneNumbers };
        }
    }
}