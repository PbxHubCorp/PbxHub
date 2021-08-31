using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Common
{
    public partial class EligibleQueueUserList
    {
        [Parameter]
        public List<User> QueueEligibleUsers { get; set; }

        [Parameter]
        public int TotalItems { get; set; }

        [Parameter]
        public HashSet<User> SelectedUsers { get; set; } = new HashSet<User>();

        [Parameter]
        public EventCallback<(int, int, string)> OnReloadTable { get; set; }
                
        
        private MudTable<User> table;
        private string SearchText = null;

        private async Task<TableData<User>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync((state.Page + 1, state.PageSize, SearchText));

            return new TableData<User> { TotalItems = TotalItems, Items = QueueEligibleUsers };
        }

        private void OnSearchHandler(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }
    }
}
