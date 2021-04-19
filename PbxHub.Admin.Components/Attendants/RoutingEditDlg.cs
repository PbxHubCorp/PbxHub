using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Attendants
{
    public partial class RoutingEditDlg : ComponentBase
    {
        [Parameter]
        public Routing RoutingModel { get; set; }
        public bool ShowDialog { get; set; }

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
