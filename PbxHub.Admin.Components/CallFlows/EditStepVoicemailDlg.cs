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
        public Sale Sale { get; set; }

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        protected override void OnParametersSet()
        {
            if (Sale == null)
            {
                Sale = new Sale();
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
