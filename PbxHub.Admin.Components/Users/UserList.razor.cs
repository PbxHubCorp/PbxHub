using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Users;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.Users
{
    public partial class UserList
    {
        [Parameter] public int ClientId { get; set; }

        [Parameter] public List<User> Users { get; set; }

        [Parameter] public EventCallback<User> OnEditUser { get; set; }

        [Parameter] public EventCallback<User> OnDeleteUser { get; set; }

        [Parameter] public EventCallback<(int, int, string)> OnReloadTable { get; set; }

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
    }
}
