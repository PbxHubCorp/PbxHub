using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Queues;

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
        public EventCallback<QueueMember> OnDeleteQueueMember { get; set; }

        [Inject]
        public IDialogService DialogService { get; set; }

        private MudTable<QueueMember> table;

        private async Task<TableData<QueueMember>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync((state.Page + 1, state.PageSize));

            switch (state.SortLabel)
            {
                case "member_name":
                    QueueMembers = (QueueMembers.OrderByDirection(state.SortDirection, o => o.fullName)).ToList();
                    break;
                case "extension":
                    QueueMembers = (QueueMembers.OrderByDirection(state.SortDirection, o => o.extension)).ToList();
                    break;
                case "priority":
                    QueueMembers = (QueueMembers.OrderByDirection(state.SortDirection, o => o.priority)).ToList();
                    break;
            }

            return new TableData<QueueMember> { TotalItems = TotalItems, Items = QueueMembers };
        }

        private async Task OnAddHandler()
        {
            await OnAddQueueMembers.InvokeAsync();
            _ = table.ReloadServerData();
        }

        private async Task OnEditHandler(QueueMember queueMember)
        {
            await OnSaveQueueMember.InvokeAsync(queueMember);
        }

        private async Task OnDeleteHandler(QueueMember queueMember)
        {
            await OnDeleteQueueMember.InvokeAsync(queueMember);
            _ = table.ReloadServerData();
        }
    }
}