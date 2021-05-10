using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueMemberList
    {
        [Parameter]
        public List<QueueMember> QueueMembers { get; set; }

        [Parameter]
        public List<User> QueueEligibleMembers { get; set; }

        [Parameter]
        public EventCallback<int> OnQueueMemberDeleted { get; set; }

        [Parameter]
        public EventCallback<List<User>> OnQueueMembersAdded { get; set; }

        [Inject]
        public IDialogService DialogService { get; set; }

        private QueueMember QueueMember;

        private async Task DeleteQueueMember(int queueMemberId)
        {
            await OnQueueMemberDeleted.InvokeAsync(queueMemberId);
        }

        private void ShowQueueMemberEditDlg(QueueMember queueMember)
        {
            var parameters = new DialogParameters { ["MemberName"] = queueMember.fullName, ["MemberPriority"] = queueMember.priority };
            DialogService.Show<QueueMemberEditDlg>("Edit Queue Memeber", parameters);
        }

        private async Task ShowQueueMemeberAddDlgAsync()
        {
            var parameters = new DialogParameters { ["QueueEligibleUsers"] = QueueEligibleMembers };
            var dialog = DialogService.Show<QueueAddUserDlg>("Add Members", parameters);
            var result = await dialog.Result;
            if (!result.Cancelled)
            {
                HashSet<User> data = (HashSet<User>)result.Data;
                await AddQueueMembers(data.ToList());
            }
        }

        private async Task AddQueueMembers(List<User> members)
        {
            await OnQueueMembersAdded.InvokeAsync(members);
        }
    }
}
