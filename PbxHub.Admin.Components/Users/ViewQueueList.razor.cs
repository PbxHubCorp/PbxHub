using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Queues;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.Components.Users
{
    public partial class ViewQueueList
    {
        [Parameter] public List<Queue> Queues { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public EventCallback<Queue> OnEditQueue { get; set; }

        [Parameter] public EventCallback<Queue> OnDeleteQueue { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        private MudTable<Queue> table;
        private string SearchText = null;

        private async Task OnEditHandler(Queue queue)
        {
            await OnEditQueue.InvokeAsync(queue);
        }

        private async Task OnDeleteHandler(Queue queue)
        {
            await OnDeleteQueue.InvokeAsync(queue);
            _ = table.ReloadServerData();
        }

        private void OnSearchHandler(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<Queue>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync(
                new ListParameters
                {
                    PageNumber = state.Page + 1,
                    PageSize = state.PageSize,
                    SearchText = SearchText
                }
            );

            switch (state.SortLabel)
            {
                case "queue_name":
                    Queues = (Queues.OrderByDirection(state.SortDirection, o => o.queueName)).ToList();
                    break;
                case "queue_type_name":
                    Queues = (Queues.OrderByDirection(state.SortDirection, o => o.queueTypeName)).ToList();
                    break;
            }

            return new TableData<Queue> { TotalItems = TotalItems, Items = Queues };
        }
    }
}
