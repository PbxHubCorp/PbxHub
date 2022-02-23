using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Users;
using PbxHub.Common.Shared;

namespace PbxHub.Admin.Components.Shared
{
    public partial class EligibleFirstUserList
    {
        [Parameter] public List<UserLite> UserLites { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public bool IsMultiple { get; set; }

        [Parameter] public HashSet<UserLite> SelectedUserLites { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public EventCallback<HashSet<UserLite>> OnSelectedUserLites { get; set; }

        private MudTable<UserLite> table;
        private string SearchText = null;

        protected override void OnParametersSet()
        {
            if (SelectedUserLites == null)
            {
                SelectedUserLites = new HashSet<UserLite>();
            }

            base.OnParametersSet();
        }

        private void OnSearchHandler(string text)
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
                    SearchTerm = SearchText
                }
            );

            switch (state.SortLabel)
            {
                case "user_name":
                    UserLites = (UserLites.OrderByDirection(state.SortDirection, o => o.fullName)).ToList();
                    break;
            }

            return new TableData<UserLite> { TotalItems = TotalItems, Items = UserLites };
        }

        private async Task OnSelectedItemsChanged(HashSet<UserLite> selectedUserLites)
        {
            if (IsMultiple == false)
            {
                if (selectedUserLites.Count > 0)
                {
                    var user = selectedUserLites.Last();
                    SelectedUserLites.Clear();
                    SelectedUserLites.Add(user);
                }
                else
                {
                    SelectedUserLites.Clear();
                }
            }
            else
            {
                SelectedUserLites = selectedUserLites;
            }


            await OnSelectedUserLites.InvokeAsync(SelectedUserLites);
        }
    }
}
