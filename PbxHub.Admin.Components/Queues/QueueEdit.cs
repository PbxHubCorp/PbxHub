using Microsoft.AspNetCore.Components;
using PbxHub.Common;
using System.Collections.Generic;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueEdit : ComponentBase
    {
        [Parameter]
        public Queue QueueModel { get; set; }

        public QueueMember model;

        [Parameter]
        public IEnumerable<QueueMember> QueueMembers { get; set; } = new List<QueueMember>();

        public QueueMemberDlg queueMemberDlg { get; set; }

        protected void ShowQueueMemberDlg(QueueMember qmodel)
        {
            model = qmodel;
            StateHasChanged();
            queueMemberDlg.Show();
        }
    }
}
