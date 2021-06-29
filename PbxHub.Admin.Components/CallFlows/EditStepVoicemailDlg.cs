using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.CallFlows
{
    public partial class EditStepVoicemailDlg
    {
        [Parameter]
        public string Title { get; set; }

        [Parameter]
        public Step Step { get; set; }

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        protected override void OnParametersSet()
        {
            if (Step == null)
            {
                Step = new Step();
            }
            base.OnParametersSet();
        }

        private void OnSubmitHandler()
        {

        }

        private void OnCancelHandler()
        {
            MudDialog.Cancel();
        }
    }
}
