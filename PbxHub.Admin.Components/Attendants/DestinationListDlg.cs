using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Attendants
{
    public partial class DestinationListDlg
    {
        [Parameter]
        public DigitRoute DigitRouteModel { get; set; }

        [Parameter]
        public List<DestinationType> DestinationTypes { get; set; }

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
    }
}
