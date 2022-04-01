using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Queues;
using PbxHub.Common.ToolTip;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueList
    {
        [Parameter] public int ClientId { get; set; }

        [Parameter] public List<Queue> Queues { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public EventCallback<Queue> OnEditQueue { get; set; }

        [Parameter] public EventCallback<Queue> OnDeleteQueue { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public List<ToolTip> ToolTips { get; set; }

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

        private string GetToolTip(string name)
        {
            if (ToolTips == null)
            {
                return string.Empty;
            }

            var tooltip = ToolTips.Find(x => x.name.ToLower() == name.ToLower());

            if (tooltip == null)
            {
                return string.Empty;
            }
            else
            {
                return tooltip.description;
            }
        }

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