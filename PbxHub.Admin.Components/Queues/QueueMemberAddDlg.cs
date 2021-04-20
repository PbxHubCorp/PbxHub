using Microsoft.AspNetCore.Components;
using PbxHub.Common;
using System.Collections.Generic;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueMemberAddDlg : ComponentBase
    {
        public bool ShowDialog { get; set; }

        [Parameter]
        public IEnumerable<QueueMember> QueueEligibleMembers { get; set; } = new List<QueueMember>();

        public void Show()
        {
            ShowDialog = true;
            StateHasChanged();
        }

        public void Close()
        {
            ShowDialog = false;
            StateHasChanged();
        }

        private void OnClickHandler(string button)
        {
            if (button == "Cancel")
            {
                ShowDialog = false;
            }
        }
    }
}
