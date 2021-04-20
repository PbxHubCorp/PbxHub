using Microsoft.AspNetCore.Components;
using PbxHub.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueMemberList : ComponentBase
    {
        [Parameter]
        public EventCallback<int> OnQueueMemberDeleted { get; set; }

        [Parameter]
        public EventCallback<List<User>> OnAddMembersToQueue { get; set; }

        [Parameter]
        public IEnumerable<QueueMember> QueueMembers { get; set; } = new List<QueueMember>();

        [Parameter]
        public IEnumerable<User> QueueEligibleMembers { get; set; } = new List<User>();

        public QueueMember model;

        public QueueMemberEditDlg memberEditDlg { get; set; }

        public QueueMemberAddDlg memberAddDlg { get; set; }

        protected async Task DeleteQueueMember(int queueMemberId)
        {
            await OnQueueMemberDeleted.InvokeAsync(queueMemberId);
        }

        protected void ShowQueueMemberEditDlg(QueueMember qmodel)
        {
            model = qmodel;
            StateHasChanged();
            memberEditDlg.Show();
        }

        protected void ShowQueueMemeberAddDlg()
        {
            StateHasChanged();
            memberAddDlg.Show();
        }

        protected async Task AddQueueMembers(List<User> members)
        {
            await OnAddMembersToQueue.InvokeAsync(members);
        }
    }
}
