using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueMemberList
    {
        [CascadingParameter]
        public List<QueueMember> QueueMembers { get; set; }

        [CascadingParameter]
        public int TotalItems { get; set; }

        [CascadingParameter]
        public List<User> QueueEligibleMembers { get; set; }

        [Parameter]
        public EventCallback<(int, int)> OnReloadTable { get; set; }

        [Parameter]
        public EventCallback<int> OnQueueMemberDeleted { get; set; }

        [Parameter]
        public EventCallback<List<User>> OnQueueMembersAdded { get; set; }

        [Parameter]
        public EventCallback<QueueMember> OnQueueMemberSaved { get; set; }

        [Inject]
        public IDialogService DialogService { get; set; }

        private QueueMember SelectedMember { get; set; }
        private MudMessageBox MBox { get; set; }
        private MudTable<QueueMember> table;

        private async Task<TableData<QueueMember>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync((state.Page + 1, state.PageSize));

            return new TableData<QueueMember> { TotalItems = TotalItems, Items = QueueMembers };
        }

        private async Task DeleteQueueMember(int queueMemberId)
        {
            SelectedMember = QueueMembers.Find(x => x.queueMemberId == queueMemberId);
            bool? result = await MBox.Show();
            if (result != null)
            {
                await OnQueueMemberDeleted.InvokeAsync(queueMemberId);
            }
        }

        private async Task ShowQueueMemberEditDlg(QueueMember queueMember)
        {
            var parameters = new DialogParameters { ["MemberName"] = queueMember.fullName, ["MemberPriority"] = queueMember.priority };
            var dialog = DialogService.Show<QueueMemberEditDlg>(null, parameters);
            var result = await dialog.Result;
            if (!result.Cancelled)
            {
                int prioirty = (int)result.Data;
                queueMember.priority = prioirty;
                await OnQueueMemberSaved.InvokeAsync(queueMember);
            }
        }

        private async Task ShowQueueMemeberAddDlg()
        {
            var parameters = new DialogParameters { ["QueueEligibleUsers"] = QueueEligibleMembers };
            var dialog = DialogService.Show<QueueAddUserDlg>(null, parameters);
            var result = await dialog.Result;
            if (!result.Cancelled)
            {
                HashSet<User> data = (HashSet<User>)result.Data;
                await OnQueueMembersAdded.InvokeAsync(data.ToList());
            }
        }
    }
}