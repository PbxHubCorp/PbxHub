using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;

namespace PbxHub.Admin.Components.PopUpBoxes
{
    public partial class ConfirmMessageBox
    {
        [Parameter]
        public string Title { get; set; }

        [Parameter]
        public string Message { get; set; }

        [Parameter]
        public EventCallback<bool> ConfirmationChanged { get; set; }

        private bool ShowMessageBox { get; set; }

        public void Show()
        {
            ShowMessageBox = true;
            StateHasChanged();
        }

        private async Task OnConfirmationChange(bool value)
        {
            ShowMessageBox = false;
            await ConfirmationChanged.InvokeAsync(value);
        }
    }
}
