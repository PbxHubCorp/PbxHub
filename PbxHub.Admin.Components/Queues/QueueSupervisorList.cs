using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueSupervisorList
    {
        [CascadingParameter]
        public List<QueueSupervisor> QueueSupervisors { get; set; }

        [CascadingParameter]
        public int TotalItems { get; set; }

        [CascadingParameter]
        public List<User> QueueEligibleSupervisors { get; set; }

        [Parameter]
        public EventCallback<(int, int)> OnReloadTable { get; set; }

        [Parameter]
        public EventCallback<int> OnQueueSupervisorDeleted { get; set; }

        [Parameter]
        public EventCallback<List<User>> OnQueueSupervisorsAdded { get; set; }

        [Inject]
        public IDialogService DialogService { get; set; }

        private QueueSupervisor SelectedSupervisor { get; set; }
        private MudMessageBox MBox { get; set; }
        private MudTable<QueueSupervisor> table;

        private async Task<TableData<QueueSupervisor>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync((state.Page + 1, state.PageSize));

            return new TableData<QueueSupervisor> { TotalItems = TotalItems, Items = QueueSupervisors };
        }

        private async Task DeleteQueueSupervisor(int queueSupervisorId)
        {
            SelectedSupervisor = QueueSupervisors.Find(x => x.queueSupervisorId == queueSupervisorId);
            bool? result = await MBox.Show();
            if (result != null)
            {
                await OnQueueSupervisorDeleted.InvokeAsync(queueSupervisorId);
            }
        }

        private async Task ShowQueueSupervisorAddDlgAsync()
        {
            var parameters = new DialogParameters { ["QueueEligibleUsers"] = QueueEligibleSupervisors };
            var dialog = DialogService.Show<QueueAddUserDlg>(null, parameters);
            var result = await dialog.Result;
            if (!result.Cancelled)
            {
                HashSet<User> data = (HashSet<User>)result.Data;
                await AddQueueSupervisors(data.ToList());
            }
        }

        private async Task AddQueueSupervisors(List<User> users)
        {
            await OnQueueSupervisorsAdded.InvokeAsync(users);
        }
    }
}