using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Queues;

namespace PbxHub.Admin.Components.Shared
{
    public partial class EligibleQueueList
    {
        [Parameter]
        public List<Queue> Queues { get; set; }

        [Parameter]
        public int TotalItems { get; set; }

        [Parameter]
        public bool IsMultiple { get; set; }

        [Parameter]
        public HashSet<Queue> SelectedQueues { get; set; }

        [Parameter]
        public EventCallback<(int, int, string)> OnReloadTable { get; set; }

        [Parameter]
        public EventCallback<HashSet<Queue>> OnSelectedQueues { get; set; }

        private MudTable<Queue> table;
        private string SearchText = null;

        protected override void OnParametersSet()
        {
            if (SelectedQueues == null)
            {
                SelectedQueues = new HashSet<Queue>();
            }

            base.OnParametersSet();
        }

        private void OnSearchHandler(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<Queue>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync((state.Page + 1, state.PageSize, SearchText));

            switch (state.SortLabel)
            {
                case "queue_name":
                    Queues = (Queues.OrderByDirection(state.SortDirection, o => o.queueName)).ToList();
                    break;
            }

            return new TableData<Queue> { TotalItems = TotalItems, Items = Queues };
        }

        private async Task OnSelectedItemsChanged(HashSet<Queue> selectedQueues)
        {
            if (IsMultiple == false)
            {
                if (selectedQueues.Count > 0)
                {
                    var user = selectedQueues.Last();
                    SelectedQueues.Clear();
                    SelectedQueues.Add(user);
                }
                else
                {
                    SelectedQueues.Clear();
                }
            }
            else
            {
                SelectedQueues = selectedQueues;
            }

            await OnSelectedQueues.InvokeAsync(SelectedQueues);
        }
    }
}
