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

        public void GetQueueMember(QueueMember qmodel)
        {
            model = qmodel;
            StateHasChanged();
        }

        protected void ShowQueueMemberDlg(QueueMember qmodel)
        {
            queueMemberDlg.Show();
        }
    }
}
