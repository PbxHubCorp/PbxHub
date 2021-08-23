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
        [Parameter]
        public List<QueueMember> QueueMembers { get; set; }

        [Parameter]
        public int TotalItems { get; set; }

        [Parameter]
        public EventCallback<(int, int)> OnReloadTable { get; set; }

        [Parameter]
        public EventCallback OnAddQueueMembers { get; set; }

        [Parameter]
        public EventCallback<QueueMember> OnSaveQueueMember { get; set; }

        [Parameter]
        public EventCallback<int> OnDeleteQueueMember { get; set; }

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

        private async Task OnAddHandler()
        {
            await OnAddQueueMembers.InvokeAsync();
            _ = table.ReloadServerData();
        }

        private async Task OnEditHandler(QueueMember queueMember)
        {
            var parameters = new DialogParameters { ["MemberName"] = queueMember.fullName, ["MemberPriority"] = queueMember.priority };
            var dialog = DialogService.Show<QueueMemberEditDlg>(null, parameters);
            var result = await dialog.Result;
            if (!result.Cancelled)
            {
                int prioirty = (int)result.Data;
                queueMember.priority = prioirty;
                await OnSaveQueueMember.InvokeAsync(queueMember);
            }
        }

        private async Task OnDeleteHandler(QueueMember queueMember)
        {
            SelectedMember = queueMember;
            bool? result = await MBox.Show();
            if (result != null)
            {
                await OnDeleteQueueMember.InvokeAsync(queueMember.queueMemberId);
                _ = table.ReloadServerData();
            }            
        }
    }
}