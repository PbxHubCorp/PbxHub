using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace PbxHub.Admin.Components.Users
{
    public partial class RingTimeEditDlg
    {
        [Parameter]
        public int RingTime { get; set; }

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        private void OnSubmitHandler()
        {
            form.Validate();
            if (ValidSuccess)
            {
                MudDialog.Close(DialogResult.Ok<int>(RingTime));
            }
        }

        private void OnCancelHandler()
        {
            MudDialog.Cancel();
        }
    }
}
