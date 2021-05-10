using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.PopUpBoxes
{
    public partial class DidListsDlg
    {
        [Parameter]
        public List<Did> Dids { get; set; }

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

        private string SearchText { get; set; }
        
        private void OnClickHandler(string button)
        {
            if (button == "Cancel")
            {
                MudDialog.Cancel();
            }
        }

        private void CheckboxClicked(Did item, bool checkedValue)
        {
            if (checkedValue)
            {
            }
            else
            {
            }
        }
    }
}
