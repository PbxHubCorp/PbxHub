using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Queues;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueSupervisorList
    {
        [Parameter]
        public List<QueueSupervisor> QueueSupervisors { get; set; }

        [Parameter]
        public int TotalItems { get; set; }

        [Parameter]
        public EventCallback<(int, int)> OnReloadTable { get; set; }

        [Parameter]
        public EventCallback OnAddQueueSupervisors { get; set; }

        [Parameter]
        public EventCallback<QueueSupervisor> OnDeleteQueueSupervisor { get; set; }

        private MudTable<QueueSupervisor> table;

        private async Task<TableData<QueueSupervisor>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync((state.Page + 1, state.PageSize));

            switch (state.SortLabel)
            {
                case "supervisor_name":
                    QueueSupervisors = (QueueSupervisors.OrderByDirection(state.SortDirection, o => o.fullName)).ToList();
                    break;
                case "extension":
                    QueueSupervisors = (QueueSupervisors.OrderByDirection(state.SortDirection, o => o.extension)).ToList();
                    break;
            }

            return new TableData<QueueSupervisor> { TotalItems = TotalItems, Items = QueueSupervisors };
        }

        private async Task OnAddHandler()
        {
            await OnAddQueueSupervisors.InvokeAsync();
            _ = table.ReloadServerData();
        }

        private async Task OnDeleteHandler(QueueSupervisor queueSupervisor)
        {
            await OnDeleteQueueSupervisor.InvokeAsync(queueSupervisor);
            _ = table.ReloadServerData();
        }
    }
}