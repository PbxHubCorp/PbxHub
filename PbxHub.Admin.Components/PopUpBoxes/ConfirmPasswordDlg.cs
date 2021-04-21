using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;

namespace PbxHub.Admin.Components.PopUpBoxes
{
    public partial class ConfirmPasswordDlg
    {
        [Parameter]
        public EventCallback<string> OnSubmitClicked { get; set; }

        [Parameter]
        public string WarningText { get; set; }

        public bool ShowDialog { get; set; }

        private string PasswordValue { get; set; }

        protected override async Task OnParametersSetAsync()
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
