using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueList
    {
        [Parameter]
        public int ClientId { get; set; }

        [Parameter]
        public List<Queue> Queues { get; set; }

        [Parameter]
        public string SearchText { get; set; }

        [Parameter]
        public int TotalItems { get; set; }

        [Parameter]
        public EventCallback<int> OnDeleteQueue { get; set; }

        [Parameter]
        public EventCallback<(int, int)> OnReloadTable { get; set; }

        private List<Queue> FilteredQueues { get; set; }
        private MudMessageBox MBox { get; set; }
        private Queue SelectedQueue { get; set; }

        protected override void OnParametersSet()
        {
            if (SearchText != null && SearchText.Length > 0)
            {
                FilteredQueues = Queues.Where(queue => queue.queueName.ToLower().Contains(SearchText.ToLower())).ToList();
            }
            else
            {
                FilteredQueues = Queues;
            }
            base.OnParametersSet();
        }

        private async Task OnDeleteHandlerAsync(int queueId)
        {
            SelectedQueue = Queues.Find(x => x.queueId == queueId);
            bool? result = await MBox.Show();
            if (result != null)
            {
                await OnDeleteQueue.InvokeAsync(queueId);
            }
        }

        private async Task<TableData<Queue>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync((state.Page, state.PageSize));

            switch (state.SortLabel)
            {
                case "queue_name":
                    Queues = (Queues.OrderByDirection(state.SortDirection, o => o.queueName)).ToList();
                    break;
                case "caller_id":
                    Queues = (Queues.OrderByDirection(state.SortDirection, o => o.appendCallerIdnameWith)).ToList();
                    break;
                case "queue_type_name":
                    Queues = (Queues.OrderByDirection(state.SortDirection, o => o.queueTypeName)).ToList();
                    break;
            }

            return new TableData<Queue> { TotalItems = TotalItems, Items = Queues };
        }
    }
}