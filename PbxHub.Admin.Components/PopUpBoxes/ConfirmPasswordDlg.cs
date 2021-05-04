using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;

namespace PbxHub.Admin.Components.PopUpBoxes
{
    public partial class ConfirmPasswordDlg
    {
        [Parameter]
        public string WarningText { get; set; }

        [Parameter]
        public EventCallback<string> OnSubmitClicked { get; set; }

        private bool ShowDialog { get; set; }
        private string PasswordValue { get; set; }

        protected override void OnParametersSet()
        {
            PasswordValue = null;
        }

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

        private async Task OnClickHandlerAsync(string button)
        {
            if (button == "Submit")
            {
                ShowDialog = false;
                await OnSubmitClicked.InvokeAsync(PasswordValue);                
            }
            if (button == "Cancel")
            {
                ShowDialog = false;
            }
        }
    }
}
