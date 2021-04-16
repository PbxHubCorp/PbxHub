using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueMemberDlg: ComponentBase
    {
        public bool ShowDialog { get; set; }

        public QueueMember queueMember { get; set; }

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
