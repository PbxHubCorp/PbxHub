using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Admin.Components.PopUpBoxes;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueEdit
    {
        [Parameter]
        public Queue Queue { get; set; }

        [Parameter]
        public List<QueueType> QueueTypes { get; set; }

        [Parameter]
        public List<QueueMember> QueueMembers { get; set; }

        [Parameter]
        public int TotalMembers { get; set; }

        [Parameter]
        public List<User> QueueEligibleMembers { get; set; }

        [Parameter]
        public List<QueueSupervisor> QueueSupervisors { get; set; }

        [Parameter]
        public int TotalSupervisors { get; set; }

        [Parameter]
        public List<User> QueueEligibleSupervisors { get; set; }

        [Parameter]
        public bool IsEdit { get; set; }

        [Parameter]
        public EventCallback<Queue> OnSaveQueue { get; set; }

        [Parameter]
        public EventCallback<(int, int)> OnReloadQueueMembersTable { get; set; }

        [Parameter]
        public EventCallback<int> OnQueueMemberDeleted { get; set; }

        [Parameter]
        public EventCallback<List<User>> OnQueueMembersAdded { get; set; }

        [Parameter]
        public EventCallback<QueueMember> OnQueueMemberSaved { get; set; }

        [Parameter]
        public EventCallback<(int, int)> OnReloadQueueSupervisorsTable { get; set; }

        [Parameter]
        public EventCallback<int> OnQueueSupervisorDeleted { get; set; }

        [Parameter]
        public EventCallback<List<User>> OnQueueSupervisorsAdded { get; set; }

        private async Task SaveQueue(Queue queue)
        {
            await OnSaveQueue.InvokeAsync(queue);
        }

        private async Task ReloadQueueMembersTable(int pageNumber, int pageSize)
        {
            await OnReloadQueueMembersTable.InvokeAsync((pageNumber, pageSize));
        }

        private async Task QueueMemberDelete(int memberId)
        {
            await OnQueueMemberDeleted.InvokeAsync(memberId);
        }

        private async Task QueueMembersAdd(List<User> members)
        {
            await OnQueueMembersAdded.InvokeAsync(members);
        }

        private async Task QueueMemberSave(QueueMember member)
        {
            await OnQueueMemberSaved.InvokeAsync(member);
        }

        private async Task ReloadQueueSupervisorsTable(int pageNumber, int pageSize)
        {
            await OnReloadQueueSupervisorsTable.InvokeAsync((pageNumber, pageSize));
        }

        private async Task QueueSupervisorDelete(int supervisorId)
        {
            await OnQueueSupervisorDeleted.InvokeAsync(supervisorId);
        }

        private async Task QueueSupervisorsAdd(List<User> supervisors)
        {
            await OnQueueSupervisorsAdded.InvokeAsync(supervisors);
        }
    }
}