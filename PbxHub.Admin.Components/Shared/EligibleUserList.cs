using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Users;

namespace PbxHub.Admin.Components.Shared
{
    public partial class EligibleUserList
    {
        [Parameter]
        public List<User> Users { get; set; }

        [Parameter]
        public int TotalItems { get; set; }

        [Parameter]
        public User SelectedUser { get; set; }

        [Parameter]
        public EventCallback<(int, int, string)> OnReloadTable { get; set; }

        [Parameter]
        public EventCallback<User> OnSelectedUser { get; set; }

        private HashSet<User> SelectedUsers { get; set; }
        private MudTable<User> table;
        private string SearchText = null;

        protected override void OnParametersSet()
        {
            if (SelectedUsers == null)
            {
                SelectedUsers = new HashSet<User>();
            }

            if (SelectedUser != null)
            {
                SelectedUsers.Clear();
                SelectedUsers.Add(SelectedUser);
            }

            base.OnParametersSet();
        }

        private void OnSearchHandler(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<User>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync((state.Page + 1, state.PageSize, SearchText));

            switch (state.SortLabel)
            {
                case "user_name":
                    Users = (Users.OrderByDirection(state.SortDirection, o => o.fullName)).ToList();
                    break;
            }

            return new TableData<User> { TotalItems = TotalItems, Items = Users };
        }

        private async Task OnSelectedItemsChanged(HashSet<User> selectedUsers)
        {
            if (selectedUsers.Count > 0)
            {
                SelectedUser = selectedUsers.Last();
                SelectedUsers.Clear();
                SelectedUsers.Add(SelectedUser);
            }
            else
            {
                SelectedUsers.Clear();
                SelectedUser = null;
            }

            await OnSelectedUser.InvokeAsync(SelectedUser);
        }
    }
}
