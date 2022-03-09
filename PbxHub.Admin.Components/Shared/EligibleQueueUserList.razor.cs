using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Users;
using PbxHub.Common.Shared;

namespace PbxHub.Admin.Components.Shared
{
    public partial class EligibleQueueUserList
    {
        [Parameter] public List<User> QueueEligibleUsers { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public bool IsMultiple { get; set; }

        [Parameter] public HashSet<User> SelectedUsers { get; set; } = new HashSet<User>();

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public EventCallback<HashSet<User>> OnSelectedUsers { get; set; }

        private MudTable<User> table;
        private string SearchText = null;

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
                case "name":
                    QueueEligibleUsers = (QueueEligibleUsers.OrderByDirection(state.SortDirection, o => o.fullName)).ToList();
                    break;
                case "extension":
                    QueueEligibleUsers = (QueueEligibleUsers.OrderByDirection(state.SortDirection, o => o.extension)).ToList();
                    break;
            }

            return new TableData<User> { TotalItems = TotalItems, Items = QueueEligibleUsers };
        }

        private void OnSearchHandler(string text)
        {
            SearchText = text;
            table.ReloadServerData();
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
