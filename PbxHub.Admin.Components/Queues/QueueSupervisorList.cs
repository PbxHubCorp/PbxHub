using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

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
        public EventCallback<int> OnDeleteQueueSupervisor { get; set; }

        private QueueSupervisor SelectedSupervisor { get; set; }
        private MudMessageBox MBox { get; set; }
        private MudTable<QueueSupervisor> table;

        private async Task<TableData<QueueSupervisor>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync((state.Page + 1, state.PageSize));

            return new TableData<QueueSupervisor> { TotalItems = TotalItems, Items = QueueSupervisors };
        }

        private async Task OnAddHandler()
        {
            await OnAddQueueSupervisors.InvokeAsync();
            _ = table.ReloadServerData();
        }

        private async Task OnDeleteHandler(QueueSupervisor queueSupervisor)
        {
            SelectedSupervisor = queueSupervisor;
            bool? result = await MBox.Show();
            if (result != null)
            {
                await OnDeleteQueueSupervisor.InvokeAsync(queueSupervisor.queueSupervisorId);
                _ = table.ReloadServerData();
            }
        }
    }
}