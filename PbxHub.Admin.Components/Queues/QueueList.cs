using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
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
        public int TotalItems { get; set; }

        [Parameter]
        public EventCallback<(int, int, string)> OnReloadTable { get; set; }

        [Parameter]
        public EventCallback<int> OnDeleteQueue { get; set; }

        private Queue SelectedQueue { get; set; }
        private MudMessageBox MBox;
        private MudTable<Queue> table;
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

        private async Task<TableData<Queue>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync((state.Page + 1, state.PageSize, SearchText));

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

        private void OnSearchHandler(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task OnDeleteHandler(Queue queue)
        {
            SelectedQueue = queue;
            bool? result = await MBox.Show();
            if (result != null)
            {
                await OnDeleteQueue.InvokeAsync(queue.queueId);
                _ = table.ReloadServerData();
            }
        }
    }
}