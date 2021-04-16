using Microsoft.AspNetCore.Components;

namespace PbxHub.Admin.Components.PopUpBoxes
{
    public partial class DidListsDlg
    {
        [Parameter]
        public bool ShowDialog { get; set; }

        public void Show()
        {
            ShowDialog = true;
        }

        public void Close()
        {
            ShowDialog = false;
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
