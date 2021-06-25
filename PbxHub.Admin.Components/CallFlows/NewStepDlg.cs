using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.CallFlows
{
    public partial class NewStepDlg
    {
        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }
                
        private string Destination { get; set; }
        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        private void OnSubmitHandler()
        {

        }

        private void OnCancelHandler()
        {
            MudDialog.Cancel();
        }
    }
}
