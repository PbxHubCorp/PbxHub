using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Attendants
{
    public partial class DestinationListDlg
    {
        [Parameter]
        public DigitRoute DigitRouteModel { get; set; }

        [Parameter]
        public List<DestinationType> DestinationTypes { get; set; }

        private static Dictionary<string, string> HEADER_TABLE_DESTINATIONTYPE = new Dictionary<string, string>()
        {
            { "name", "Name" }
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

        private void CheckboxClicked(DestinationType item, bool checkedValue)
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
