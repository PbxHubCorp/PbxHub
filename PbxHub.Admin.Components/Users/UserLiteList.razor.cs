using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Users;
using PbxHub.Common.ToolTip;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.Components.Users
{
    public partial class UserLiteList
    {
        [Parameter] public List<UserLite> Users { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public EventCallback<UserLite> OnEditUser { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public List<ToolTip> ToolTips { get; set; }

        private MudTable<UserLite> table;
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

        private async Task OnEditHandler(UserLite user)
        {
            await OnEditUser.InvokeAsync(user);
        }

        private void OnSearch(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<UserLite>> Reload(TableState state)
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
                case "user_name":
                    Users = (Users.OrderByDirection(state.SortDirection, o => o.fullName)).ToList();
                    break;
                case "portal_email":
                    Users = (Users.OrderByDirection(state.SortDirection, o => o.portalEmail)).ToList();
                    break;
                case "client_name":
                    Users = (Users.OrderByDirection(state.SortDirection, o => o.clientName)).ToList();
                    break;
            }

            return new TableData<UserLite> { TotalItems = TotalItems, Items = Users };
        }
    }
}
