using Microsoft.AspNetCore.Components;
using PbxHub.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueSupervisorList
    {
        [Parameter]
        public List<QueueSupervisor> QueueSupervisors { get; set; }

        [Parameter]
        public List<User> QueueEligibleSupervisors { get; set; }

        [Parameter]
        public EventCallback<int> OnQueueSupervisorDeleted { get; set; }

        [Parameter]
        public EventCallback<List<User>> OnQueueSupervisorsAdded { get; set; }

        private static Dictionary<string, string> HEADER_TABLE_QUEUESUPERVISOR = new Dictionary<string, string>()
        {
            { "fullName", "Name" },
            { "extension", "Extension" }
        };

        private QueueAddUserDlg SupervisorAddDlg { get; set; }

        private async Task DeleteQueueSupervisor(int queueSupervisorId)
        {
            await OnQueueSupervisorDeleted.InvokeAsync(queueSupervisorId);
        }

        private void ShowQueueSupervisorAddDlg()
        {
            StateHasChanged();
            SupervisorAddDlg.Show();
        }

        private async Task AddQueueSupervisors(List<User> users)
        {
            await OnQueueSupervisorsAdded.InvokeAsync(users);
        }
    }
}
