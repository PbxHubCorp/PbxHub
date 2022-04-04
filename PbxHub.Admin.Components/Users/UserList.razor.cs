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
    public partial class UserList
    {
        [Parameter] public int ClientId { get; set; }

        [Parameter] public List<User> Users { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public EventCallback<User> OnEditUser { get; set; }

        [Parameter] public EventCallback<User> OnDeleteUser { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public List<ToolTip> ToolTips { get; set; }

        private MudTable<User> table;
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

        private async Task OnEditHandler(User user)
        {
            await OnEditUser.InvokeAsync(user);
        }

        private async Task OnDeleteHandler(User user)
        {
            await OnDeleteUser.InvokeAsync(user);
            _ = table.ReloadServerData();
        }

        private void OnSearch(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<User>> Reload(TableState state)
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
                case "license_name":
                    Users = (Users.OrderByDirection(state.SortDirection, o => o.licenseTypeName)).ToList();
                    break;
                case "user_email":
                    Users = (Users.OrderByDirection(state.SortDirection, o => o.voiceMailEmail)).ToList();
                    break;
                case "extension":
                    Users = (Users.OrderByDirection(state.SortDirection, o => o.extension)).ToList();
                    break;
            }

            return new TableData<User> { TotalItems = TotalItems, Items = Users };
        }
    }
}