using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Users;
using PbxHub.Common.Shared;

namespace PbxHub.Admin.Components.Shared
{
    public partial class EligibleUserList
    {
        [Parameter] public List<User> Users { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public bool IsMultiple { get; set; }

        [Parameter] public HashSet<User> SelectedUsers { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public EventCallback<HashSet<User>> OnSelectedUsers { get; set; }

        private MudTable<User> table;
        private string SearchText = null;

        protected override void OnParametersSet()
        {
            if (SelectedUsers == null)
            {
                SelectedUsers = new HashSet<User>();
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
                case "user_name":
                    Users = (Users.OrderByDirection(state.SortDirection, o => o.fullName)).ToList();
                    break;
            }

            return new TableData<User> { TotalItems = TotalItems, Items = Users };
        }

        private async Task OnSelectedItemsChanged(HashSet<User> selectedUsers)
        {
            if (IsMultiple == false)
            {
                if (selectedUsers.Count > 0)
                {
                    var user = selectedUsers.Last();
                    SelectedUsers.Clear();
                    SelectedUsers.Add(user);
                }
                else
                {
                    SelectedUsers.Clear();
                }
            }
            else
            {
                SelectedUsers = selectedUsers;
            }

            await OnSelectedUsers.InvokeAsync(SelectedUsers);
        }
    }
}
