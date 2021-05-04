using Microsoft.AspNetCore.Components;
using PbxHub.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueSupervisorList
    {
        [Parameter]
        public List<QueueMember> QueueMembers { get; set; }

        [Parameter]
        public List<User> QueueEligibleMembers { get; set; }

        [Parameter]
        public EventCallback<int> OnQueueMemberDeleted { get; set; }

        [Parameter]
        public EventCallback<List<User>> OnAddMembersToQueue { get; set; }

        private static Dictionary<string, string> HEADER_TABLE_QUEUEMEMBER = new Dictionary<string, string>()
        {
            { "fullName", "Name" },
            { "extension", "Extension" },
            { "priority", "Prority" }
        };

        private QueueMember QueueMember;
        private QueueMemberEditDlg MemberEditDlg { get; set; }
        private QueueMemberAddDlg MemberAddDlg { get; set; }

        private async Task DeleteQueueMember(int queueMemberId)
        {
            await OnQueueMemberDeleted.InvokeAsync(queueMemberId);
        }

        private void ShowQueueMemberEditDlg(QueueMember qmodel)
        {
            QueueMember = qmodel;
            StateHasChanged();
            MemberEditDlg.Show();
        }

        private void ShowQueueMemeberAddDlg()
        {
            StateHasChanged();
            MemberAddDlg.Show();
        }

        private async Task AddQueueMembers(List<User> members)
        {
            await OnAddMembersToQueue.InvokeAsync(members);
        }
    }
}
