using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.PopUpBoxes
{
    public partial class DidListsDlg
    {
        [Parameter]
        public List<Did> Dids { get; set; }

        private static Dictionary<string, string> HEADER_TABLE_DID = new Dictionary<string, string>()
        {
            { "phoneNumber", "Phone Number" }
        };

        private bool ShowDialog { get; set; }
        private string SearchText { get; set; }
        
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
