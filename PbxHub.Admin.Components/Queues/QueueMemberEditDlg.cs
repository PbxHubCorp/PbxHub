using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueMemberEditDlg
    {
        [Parameter]
        public QueueMember QueueMember { get; set; }

        [Parameter]
        public string MemberName { get; set; }

        [Parameter]
        public int MemberPriority { get; set; }

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        private void OnSubmitHandler()
        {
            form.Validate();
            if (ValidSuccess)
            {
                MudDialog.Close(DialogResult.Ok<int>(MemberPriority));
            }
        }

        private void OnCancelHandler()
        {
            MudDialog.Cancel();
        }

        private string ValidatePriority(int priority)
        {
            if (priority < 1 || priority > 100)
            {
                return "Value for Priority must be between 1 and 100.";
            }
            return null;
        }
    }
}
