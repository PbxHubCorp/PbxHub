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
    public partial class QueueSupervisorList
    {
        [Parameter] public List<QueueSupervisor> QueueSupervisors { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public EventCallback OnAddQueueSupervisors { get; set; }

        [Parameter] public EventCallback<QueueSupervisor> OnDeleteQueueSupervisor { get; set; }

        [Parameter] public List<ToolTip> ToolTips { get; set; }

        private MudTable<QueueSupervisor> table;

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

        private async Task<TableData<QueueSupervisor>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync(
                new ListParameters
                {
                    PageNumber = state.Page + 1,
                    PageSize = state.PageSize
                }
            );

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