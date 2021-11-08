using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Users;

namespace PbxHub.Admin.Components.Shared
{
    public partial class EligibleFirstUserList
    {
        [Parameter]
        public List<UserLite> UserLites { get; set; }

        [Parameter]
        public int TotalItems { get; set; }

        [Parameter]
        public UserLite SelectedUserLite { get; set; }        

        [Parameter]
        public EventCallback<(int, int, string)> OnReloadTable { get; set; }

        [Parameter]
        public EventCallback<UserLite> OnSelectedUserLite { get; set; }

        private HashSet<UserLite> SelectedUserLites { get; set; }
        private MudTable<UserLite> table;
        private string SearchText = null;

        protected override void OnParametersSet()
        {
            if (SelectedUserLites == null)
            {
                SelectedUserLites = new HashSet<UserLite>();
            }

            if (SelectedUserLite != null)
            {
                SelectedUserLites.Clear();
                SelectedUserLites.Add(SelectedUserLite);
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
            await OnReloadTable.InvokeAsync((state.Page + 1, state.PageSize, SearchText));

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
            if (selectedUserLites.Count > 0)
            {
                SelectedUserLite = selectedUserLites.Last();
                SelectedUserLites.Clear();
                SelectedUserLites.Add(SelectedUserLite);
            }
            else
            {
                SelectedUserLites.Clear();
                SelectedUserLite = null;
            }

            await OnSelectedUserLite.InvokeAsync(SelectedUserLite);
        }
    }
}
